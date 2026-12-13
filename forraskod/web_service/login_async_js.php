<?php
     session_start();
    
    //Ha get methodda szólítják meg a php filet, lekezeljük
    if ($_SERVER["REQUEST_METHOD"] !== "POST") {
        header("Content-Type: text/html; charset=utf-8");
        echo "<h3>Kérés elutasítva<br> A szerver nem tudja a kérést teljesíteni</h3>";
        exit;
    }

    require_once "php_config.php";


 /*-----------------------------------------------------------------------------------------------------------------------------------
 |||||||||||||||||||||||||||||||||||||||||||| Adatbázis kapcsolódás, ellenőrzés ||||||||||||||||||||||||||||||||||||||||||||||||||||||
 //-----------------------------------------------------------------------------------------------------------------------------------*/

    try {
        //throw new mysqli_sql_exception("Szimulált adatbázis hiba!");
        $conn = mysqli_connect($servername, $username, $password, $dbname, $port);
    } 
    catch (mysqli_sql_exception $sql_ex) {
        echo json_encode(
            [
                "success" => false,
                "connecting_error" => true,
                "conn_msg" => "Adatbázis</br>elérhetetlen!"
            ]
        );
        exit;
    }
    $conn->set_charset("utf8mb4");

 //---------------------------------------Token ellenőrzés, időszak lekérdezése (PHP session változók megadása)---------------------------------------
   
    header("Content-Type: application/json; charset=utf-8");
    // JSON body beolvasása (nem $_POST, mert fetch JSON-t küld!)
    $data = json_decode(file_get_contents("php://input"), true);
    $email = $data["email"];
    $password = $data["password"];

    try {
        //throw new mysqli_sql_exception("Szimulált adatbázis hiba!");
        $stmt = $conn->prepare("SELECT * FROM users WHERE email = ? AND password_hash = SHA2(?, 256) AND is_verified = 1 and deleted_user = 0");
        $stmt->bind_param("ss", $email, $password);
        $stmt->execute();

        $result = $stmt->get_result();
        $user = $result->fetch_assoc();

        if ($user === null) {
            $stmt = $conn->prepare("SELECT * FROM users WHERE email = ? AND password_hash = SHA2(?, 256) AND is_verified = 0 and deleted_user = 0");
            $stmt->bind_param("ss", $email, $password);
            $stmt->execute();

            $result = $stmt->get_result();
            $user = $result->fetch_assoc();

            if ($user !== null) {
                echo json_encode([
                    "success"          => false,
                    "connecting_error" => false,
                    "msg"              => "Felhasználó<br>nincs aktiválva!"
                ]);
                exit;
            }
        }

        if ($user !== null) {
            //Meglévő tokenek törlése, amik már lejártak
            $stmt = $conn->prepare("DELETE FROM tokens WHERE user_id = ? AND expires_at < NOW()");
            $stmt->bind_param("i", $user["user_id"]);
            $stmt->execute();

            // Token generálás és mentés
            $token_life_time = 30; // Token élettartama percben
            date_default_timezone_set("Europe/Budapest");
            $token_expires_at = date("Y-m-d H:i:s", strtotime("+".$token_life_time." minute"));
            $token = bin2hex(random_bytes(32));
            $token_created_at = date("Y-m-d H:i:s");

            $stmt = $conn->prepare("INSERT INTO tokens (user_id, token, expires_at, created_at)
                                    VALUES (?, ?, ?, ?)");
            $stmt->bind_param("isss", $user["user_id"], $token, $token_expires_at, $token_created_at);
            $stmt->execute();


            /*Lekérdezzük az aktuális vizsgaidőszakot és a maximális próbálkozások számát, a coalesce mindig az első nem null értéket adja vissza.
            Ha nincs vizsgaidőszak akkor a where nem teljesül tehát az első eset null lesz.
            Az aktuális periódus kezdő és végső dátumot mindig kiolvassa*/
            $stmt_exam_period = $conn->prepare("SELECT 
                                                id as exam_period_id,
                                                start_date, 
                                                end_date, 
                                                COALESCE(
                                                    (SELECT max_attempts 
                                                    FROM exam_period 
                                                    WHERE CURDATE() BETWEEN start_date AND end_date and valid = 1
                                                    LIMIT 1),
                                                    (SELECT setting_value 
                                                    FROM exam_default 
                                                    WHERE setting_key = 'default_max_attempts')
                                                ) AS current_max_attempts
                                            FROM exam_period
                                            WHERE valid = 1;");
            $stmt_exam_period->execute();
            $result_exam_period = $stmt_exam_period->get_result();
            $row_data = $result_exam_period->fetch_assoc();
            $exam_period_data = $row_data;

            
            $exam_period_start_date = $exam_period_data['start_date'] . " 00:00:00";
            $exam_period_end_date = $exam_period_data['end_date'] . " 23:59:59";
            
            // PHP session változók beállítása a vizsgaidőszak kezdő és záró dátumára
            $_SESSION["is_it_exam_period"] = ($exam_period_start_date <= date("Y-m-d H:i:s") && $exam_period_end_date >= date("Y-m-d H:i:s")) ? true : false;
            $_SESSION["exam_period_start_date"] = $exam_period_start_date;
            $_SESSION["exam_period_end_date"] = $exam_period_end_date;
            $_SESSION["exam_period_id"] = $exam_period_data['exam_period_id'];
          
            echo json_encode([
                "success"            => true,
                "token"              => $token,
                "token_expires_at"   => $token_expires_at,
                "token_created_at"   => $token_created_at,
                "firstName"          => $user["first_name"],
                "userID"             => $user["user_id"],
                "msg"                => "Sikeres bejelentkezés!",
                "result_exam_period" => $exam_period_data,
                "is_it_exam_period"  => $_SESSION["is_it_exam_period"]
                ]
            );
        }
        else {
            echo json_encode([
                "success"          => false,
                "connecting_error" => false,
                "msg"              => "Sikertelen</br>bejelentkezés!"
            ]);
        }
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