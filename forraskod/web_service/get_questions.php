<?php
    
    session_start();
    /*
        $_SESSION["is_it_exam_period"] = bool; // vizsgaidőszak van-e
        $_SESSION["exam_period_start_date"] = datetime formátumban; // vizsgaidőszak kezdete
        $_SESSION["exam_period_end_date"] = datetime formátumban; // vizsgaidőszak vége
        $_SESSION["exam_period_id"] = int; // vizsgaidőszak azonosítója
    */
    $_SESSION["exam_start_time"] = time();// vizsga kezdési időpontja (Unix timestamp)
    $_SESSION["exam_end_time"] = $_SESSION["exam_start_time"] + (3 * 60); // 3 perc (180 mp) hozzáadása az exam_start időhöz

    //---------------------------------------Adatbázis kapcsolódás, ellenőrzés---------------------------------------
    require_once "php_config.php"; 

    try {
        $conn = mysqli_connect($servername, $username, $password, $dbname, $port);
        $conn->set_charset("utf8mb4");
    } 
    catch (mysqli_sql_exception $sql_e) {
        echo json_encode([
                "success" => false,
                "connecting_error" => true,
                "conn_msg" => "Adatbázis kapcsolódási hiba: " . $sql_e->getMessage()
            ]
        );
        exit;
    }
    //---------------------------------------Token ellenőrzés---------------------------------------
    try {
        header("Content-Type: application/json");
        $headers = getallheaders();
        $token = null;
        $token_valid = null;

        if (isset($headers['Authorization'])) {
            $authHeader = $headers['Authorization'];
            
            if (preg_match('/Bearer\s(\S+)/', $authHeader, $matches)) {  //preg_match() a $matches tömbe teszi a token értékét, ha van egyezés
                $token = $matches[1];
            }           

            if ($token !== null) {
                // Token ellenőrzése az adatbázisban
                $stmt = $conn->prepare("SELECT token_id, user_id, token, expires_at, created_at, CURRENT_TIMESTAMP AS present_time 
                                        FROM `tokens` 
                                        WHERE token = ?"
                );
                $stmt->bind_param("s", $token); 
                $stmt->execute();
                $result = $stmt->get_result();

                if ($token_dates = $result->fetch_assoc()) {
                    $userId = $token_dates['user_id'];
                    $exp = strtotime($token_dates['expires_at']);

                    $now = strtotime($token_dates['present_time']); 

                    $token_valid = ($exp > $now) ? true : null;
                }
            }
        }

        // Ha nincs token, hibás a token, vagy lejárt, megszakítjuk a futást
        if ($token_valid === null) {
            http_response_code(401); // Unauthorized
            
            echo json_encode([
                "success" => false,
                "token_error" => true,
                "token" => $token,
                "error_msg" => "Érvénytelen vagy lejárt token!"
            ]);

            return;
        }
        
        //---------------------------------------Vizsgaidőszak ellenőrzés---------------------------------------
        /*$_SESSION["is_it_exam_period"] = bool; // vizsgaidőszak van-e
        $_SESSION["exam_period_start_date"] = datetime formátumban; // vizsgaidőszak kezdete
        $_SESSION["exam_period_end_date"] = datetime formátumban; // vizsgaidőszak vége
        $_SESSION["exam_period_id"] = int; // vizsgaidőszak azonosítója
        */
        if (date("Y-m-d H:i:s") > $_SESSION["exam_period_end_date"]) {
            http_response_code(403); // Forbidden
            
            echo json_encode([
                "success" => false,
                "exam_period_error" => true,
                "error_msg" => "A vizsgaidőszak már lezárult!",
            ]);

            return;
        }

        //---------------------------------------Próbálkozások számának kiolvasása az adatbázisból---------------------------------------
    
        /*SELECT COUNT(DISTINCT answered_at) AS idopontok_szama
        FROM `user_answers`
        WHERE user_id = 2;*/
        if ( $_SESSION["is_it_exam_period"] === true) {
            $stmt = $conn->prepare("SELECT 
                                        COUNT(DISTINCT answered_at) AS count
                                    FROM user_answers 
                                    WHERE user_id = ? and answered_at BETWEEN ? AND ? and exam_period_id = ?");

            $stmt->bind_param("issi", $userId, $_SESSION["exam_period_start_date"], $_SESSION["exam_period_end_date"], $_SESSION["exam_period_id"]);
        }
        else {
            $stmt = $conn->prepare("SELECT COUNT(DISTINCT answered_at) AS count FROM user_answers WHERE user_id = ? and exam_period_id = ?");
            $stmt->bind_param("ii", $userId, $_SESSION["exam_period_id"]);
        }
        $stmt->execute();
        $result = $stmt->get_result();
        $row = $result->fetch_assoc();
       
        $submitted_answer_count = $row ? (int)$row['count'] : 0;
        
        //---------------------------------------Try limit lekérdezése, bár a loginnél is le van kérdezve---------------------------------------
        $stmt = $conn->prepare("SELECT COALESCE(
                                        (
                                            SELECT max_attempts 
                                            FROM exam_period 
                                            WHERE CURDATE() BETWEEN start_date AND end_date 
                                            AND valid = 1
                                            LIMIT 1
                                        ),
                                        (
                                            SELECT CAST(setting_value AS UNSIGNED) 
                                            FROM exam_default 
                                            WHERE setting_key = 'default_max_attempts'
                                        )
                                    ) AS current_max_attempts;");
        $stmt->execute();
        $result = $stmt->get_result();
        $row_data = $result->fetch_assoc();

        $try_limit = (int)$row_data['current_max_attempts'];
        //$try_limit = 69;  // Maximális próbálkozások száma
        if ($submitted_answer_count >= $try_limit) {
            
            echo json_encode([
                "success" => false,
                "try_limit_reached" => true,
                "error_msg" => "Elérted a maximális próbálkozások számát ami: $try_limit!"
            ]);
            return;
        }


        /*-----------------------------------------------------------------------------------------------------------------------------------
        |||||||||||||||||||||||||||||||||||||||||||| Kérés válasz asszociációs tömb létrehozása |||||||||||||||||||||||||||||||||||||||||||||
        //-----------------------------------------------------------------------------------------------------------------------------------*/
        //Egy tömb készítése az 5 random kérdés ID-jának tárolására
        $question_id = [];
        while (count($question_id) < 5) {
            $id = rand(1, 501);
            if (!in_array($id, $question_id)) {
                $question_id[] = $id;
            }
        }

        //$conn->set_charset("utf8mb4");

            /*
            SELECT q.question_id, q.question_text, a.answer_text
            FROM questions q
            JOIN answers a ON q.question_id = a.question_id
            WHERE q.question_id IN (42, 56, 48, 1, 49)
            ORDER by q.question_id, a.is_correct desc  <-- fontos a mert így a helyes válasz mindig első válasz lesz, így a shuffle() után is biztosan megmarad az 1 helyes és 2 helytelen válasz minden kérdéshez.
            */
            
        $stmt = $conn->prepare("SELECT q.question_id, q.question_text, a.answer_id, a.answer_text, a.is_correct
                                FROM questions q 
                                JOIN answers a ON q.question_id = a.question_id 
                                WHERE q.question_id IN (?, ?, ?, ?, ?)
                                ORDER by q.question_id, a.is_correct desc
                                "
        );
        $stmt->bind_param("iiiii", $question_id[0], $question_id[1], $question_id[2], $question_id[3], $question_id[4]);
        $stmt->execute();

        $result = $stmt->get_result();
        $data = $result->fetch_all(MYSQLI_ASSOC); //egy associatív tömb az eredménye

            /* A data tömb példa:
        {
        "php_data": [
            {
                "question_id": 22,
                "question_text": "What is localhost?",
                "answer_id": 106,
                "answer_text": "Own machine",
                "is_correct": 1
            },
        */

        $grouped_questions = [];
        
        foreach ($data as $row) {
            $q_id = $row['question_id'];
            
            // a legelső előfordulásnál létrehozzuk a kérdés tömbjét
            if (!isset($grouped_questions[$q_id])) {
                $grouped_questions[$q_id] = [
                    'question_id'   => $q_id,
                    'question_text' => $row['question_text'],
                    'answers'       => []
                ];
            }
            
            // ELLENŐRZÉS: Ha már van 3 válaszunk ehhez a kérdéshez, 
            // a többit átugorjuk (így pontosan 1 helyes és 2 helytelen marad meg, hiszen az ORDER BY a.is_correct desc miatt a helyes válasz kerül előre)
            if (count($grouped_questions[$q_id]['answers']) >= 4) {
                continue;
            }
            
            // Egyszerűen hozzáadjuk a választ a kérdéshez
            $grouped_questions[$q_id]['answers'][] = [
                'answer_id'   => $row['answer_id'],
                'answer_text' => $row['answer_text'],
                //'is_correct'  => $row['is_correct'] // teszthez kell!!!!!
            ];
        }

        // Válaszoknak a sorend keverése minden kérdéshez
        foreach ($grouped_questions as &$question) {
            shuffle($question['answers']);
        }

        unset($question);
        // index reset
        $final_questions = array_values($grouped_questions);

        echo json_encode([
            //"php_data" => $data,
            "success"   => true,
            "questions" => $final_questions,
            "exam_start_time" => $_SESSION["exam_start_time"],
            "exam_end_time" => $_SESSION["exam_end_time"],
            "is_it_exam_period" => $_SESSION["is_it_exam_period"],
            "exam_period_start_date" => $_SESSION["exam_period_start_date"],
            "current_submitted_answer_count" => $submitted_answer_count + 1
        ], JSON_PRETTY_PRINT | JSON_UNESCAPED_UNICODE);

    }

    catch (mysqli_sql_exception $sql_ex) {
        echo json_encode([
            "success"          => false,
            "connecting_error" => false,
            "msg"              => "Adatbázis hiba: " . $sql_ex->getMessage()
        ]);
    }
    
    finally {
        if (isset($stmt)) {
            $stmt->close();
        }
        if (isset($conn)) {
            $conn->close();
        }
    }

?>