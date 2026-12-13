<?php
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

                if ($token_data = $result->fetch_assoc()) {
                    $userId = $token_data['user_id'];

                    $exp = strtotime($token_data['expires_at']);
                    $now = strtotime($token_data['present_time']); 

                    $token_valid = ($exp > $now) ? true : null;
                }
            }
        }

        // Ha nincs token, hibás a token, vagy lejárt, megszakítjuk a futást, és visszaküldünk egy hibás választ és kilépünk a scriptből
        if ($token_valid === null) {
            http_response_code(401); // Unauthorized
            
            echo json_encode([
                "success" => false,
                "token_error" => true,
                "error_msg" => "Érvénytelen vagy lejárt token!",
            ]);

            return;
        }

        //select id, title, start_time as start, end_time as end, background_color as color from calendar;
        $stmt = $conn->prepare("SELECT 
                                    id, 
                                    title, 
                                    DATE_FORMAT(start_time, '%Y-%m-%dT%H:%i:%s') as start, 
                                    DATE_FORMAT(end_time, '%Y-%m-%dT%H:%i:%s') as end, 
                                    background_color as color 
                                FROM calendar;"
                            );
                $stmt->execute();
                $result = $stmt->get_result();
                $events = $result->fetch_all(MYSQLI_ASSOC);


        echo json_encode([
                "success"            => true,
                "token"              => $token,
                "events"             => $events 
            ]
        );
    }  
    // Ha a SQL lekérdezés során hiba történik, elküldjük a hibát a kliensnek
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