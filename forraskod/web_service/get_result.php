<?php

    session_start();
    
    header("Content-Type: application/json");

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

    //*********************************************Token ellenőrzés*********************************************
    try {
        $headers = getallheaders();
        $token = null;
        $token_valid = null;

        if (isset($headers['authorization'])) {
            $authHeader = $headers['authorization'];
                
            if (preg_match('/Bearer\s(\S+)/', $authHeader, $matches)) { 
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
                    $exp = strtotime($token_dates['expires_at']);

                    $now = strtotime($token_dates['present_time']); 

                    $token_valid = ($exp > $now) ? true : null;
                }
                //$stmt->close();
            }
        }

        // Ha nincs token, hibás a token, vagy lejárt, megszakítjuk a futást
        if ($token_valid === null) {
            http_response_code(401);
            echo json_encode([
                "success" => false,
                "token_error" => true,
                "error" => "Érvénytelen vagy lejárt token!",
            ]);
            //$conn->close();
            return;
        }

        // Lejárt vizsgaidő kezelése
        $exam_end_time = $_SESSION["exam_end_time"] ?? 0;

        if ($exam_end_time < time()) {
            http_response_code(403); // Forbidden (a token jó, de az akció már nem engedélyezett)
            echo json_encode([
                "success" => false,
                "token_error" => false,
                "time_expired" => true,
                "error" => "Az idő lejárt!",
            ]);
            //$conn->close();
            return;
        }

        //*********************************************Válaszok mentése az adatbázisba*********************************************

        // JSON body beolvasása
        $raw_json = file_get_contents("php://input");
        $parsedBody = json_decode($raw_json, true);
        $data = json_decode($parsedBody['body'], true);
        $userId = $data['userID'];
        $answers = $data['answers'];
        $databaseRows = array_map(function($answerId) use ($userId) {
            return [
                'user_id' => (int)$userId, // Típuskényszerítés egésszé (int)
                'answer_id' => (int)$answerId
            ];
        }, $answers);
        //echo json_encode($databaseRows);

        //---------------------------------------Esetleges korábbi válaszok valid értékének felülírása---------------------------------------

        $stmt = $conn->prepare("SELECT * FROM user_answers WHERE user_id = ? and valid = True");
        $stmt->bind_param("i", $userId);
        $stmt->execute();
        $existingAnswers = $stmt->get_result();
        //$stmt->close();

        if ($existingAnswers->num_rows > 0) {
            $stmt = $conn->prepare("UPDATE user_answers SET valid = ? WHERE user_id = ? and valid = True");
            $set_value = False;
            $stmt->bind_param("ii", $set_value, $userId);
            $stmt->execute();
            //$stmt->close();
        }  
            
            /*
            INSERT INTO user_answers (user_id, answer_id)
            VALUES (56, 89);
            */

        //---------------------------------------Időszak lekérése az adatbázisból---------------------------------------
        /*$stmt = $conn->prepare("SELECT id FROM exam_period WHERE valid = 1");
        $stmt->execute();
        $result = $stmt->get_result();
        $row_data = $result->fetch_assoc();
        $exam_period_id = (int)$row_data["id"];
        $stmt->close();*/

        //Ez már le van tárolva a session-ben: get_questions.php-ban, így nem kell újra lekérdezni az adatbázisból
        $exam_period_id = $_SESSION["exam_period_id"];

        //---------------------------------------Válaszok beszúrása az adatbázisba---------------------------------------
        
        $stmt = $conn->prepare("INSERT INTO user_answers (user_id, answer_id, valid, exam_period_id)
                                VALUES (?, ?, True, ?),
                                    (?, ?, True, ?),
                                    (?, ?, True, ?),
                                    (?, ?, True, ?),
                                    (?, ?, True, ?)
        ");
        $stmt->bind_param("iiiiiiiiiiiiiii",
                                    $databaseRows[0]["user_id"], $databaseRows[0]["answer_id"], $exam_period_id,
                                    $databaseRows[1]["user_id"], $databaseRows[1]["answer_id"], $exam_period_id,
                                    $databaseRows[2]["user_id"], $databaseRows[2]["answer_id"], $exam_period_id,
                                    $databaseRows[3]["user_id"], $databaseRows[3]["answer_id"], $exam_period_id,
                                    $databaseRows[4]["user_id"], $databaseRows[4]["answer_id"], $exam_period_id
        );
        $stmt->execute();
        //$stmt->close();

        //*********************************************Wide tábla lekérése*********************************************
        /*
            SELECT 
                ua.user_id, 
                u.last_name, 
                ua.answered_at, 
                q.question_id, 
                q.question_text, 
                a.answer_id, 
                a.answer_text, 
                a.is_correct 
            FROM user_answers AS ua 
            LEFT JOIN users AS u ON u.user_id = ua.user_id
            LEFT JOIN answers AS a ON a.answer_id = ua.answer_id
            LEFT JOIN questions AS q ON q.question_id = a.question_id
            WHERE ua.user_id = 2;
        */
        
        $stmt = $conn->prepare("SELECT 
                ua.user_id, 
                u.last_name, 
                ua.answered_at, 
                q.question_id, 
                q.question_text, 
                a.answer_id, 
                a.answer_text, 
                a.is_correct,
                q.explain
            FROM user_answers AS ua 
            LEFT JOIN users AS u ON u.user_id = ua.user_id
            LEFT JOIN answers AS a ON a.answer_id = ua.answer_id
            LEFT JOIN questions AS q ON q.question_id = a.question_id
            WHERE ua.user_id = ? and valid = True");
        $stmt->bind_param("i", $userId);
        $stmt->execute();
        $wide_table = $stmt->get_result();
        //$stmt->close();


        //*********************************************Teszt eredmény lekérése*********************************************
        /*
            SELECT 
                COUNT(ua.user_id) AS count_of_answers, 
                SUM(a.is_correct) AS total_correct, 
                ROUND((SUM(a.is_correct) * 100.0) / NULLIF(COUNT(ua.user_id), 0), 1) AS success_rate_percentage
            FROM user_answers AS ua 
            LEFT JOIN answers AS a ON a.answer_id = ua.answer_id
            WHERE ua.user_id = 2;
        */
        $stmt = $conn->prepare("SELECT 
                COUNT(ua.user_id) AS count_of_answers, 
                SUM(a.is_correct) AS total_correct, 
                ROUND((SUM(a.is_correct) * 100.0) / NULLIF(COUNT(ua.user_id), 0), 1) AS success_rate_percentage
            FROM user_answers AS ua 
            LEFT JOIN answers AS a ON a.answer_id = ua.answer_id
            WHERE ua.user_id = ? and valid = True");
        $stmt->bind_param("i", $userId);
        $stmt->execute();
        $result = $stmt->get_result();
        $test_data=mysqli_fetch_all($result, MYSQLI_ASSOC);
        $test_result_test = $test_data[0];  // A tömben csak egy sor van, így az első elemet vesszük ki, feloldjuk a tömböt, mivel felesleges
        //$stmt->close();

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

        echo json_encode([
            "success" => true,
            "connecting_error" => false,
            "wide_table" => $wide_table->fetch_all(MYSQLI_ASSOC),
            "test_results" =>[
                "count_of_answers" => (int)$test_result_test["count_of_answers"],
                "total_correct" => (int)$test_result_test["total_correct"],
                "success_rate_percentage" => (float)$test_result_test["success_rate_percentage"]
            ],
            "submitted_answer_count" => $submitted_answer_count,
            "try_limit" => $try_limit,
            "exam_start_time" => $_SESSION["exam_start_time"],
            "exam_end_time" => $_SESSION["exam_end_time"],
            "is_it_exam_period" => $_SESSION["is_it_exam_period"]
        ]);
    }

    catch (mysqli_sql_exception $sql_ex) {
        echo json_encode([
            "success"          => false,
            "connecting_error" => false,
            "msg"              => "Hiba történt a lekérdezés során: " . $sql_ex->getMessage()
        ]);
    }

    finally {
        /* Ez a rész MINDENKÉPPEN lefut (siker és hiba esetén is)
        megvizsgáljuk először, hogy létezik-e a $stmt és $conn változó, 
        mielőtt bezárnánk őket, mert különben hibát dobna, 
        ha a try blokkban nem jött volna létre a kapcsolat vagy a prepared statement. */
        
        if (isset($stmt)) {
            $stmt->close();
        }
        if (isset($conn)) {
            $conn->close();
        }
    }

?>