<?php  
    if ($_SERVER["REQUEST_METHOD"] !== "POST") {
        header("Content-Type: application/json; charset=utf-8");
        echo json_encode([
            "success" => false, 
            "msg" => "Ez a végpont csak POST kéréseket fogad!"
        ]);
        exit;
    }

    header("Content-Type: application/json");

    require_once "php_config.php";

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

    // JSON body beolvasása (nem $_POST, mert fetch JSON-t küldi!)
    $data = json_decode(file_get_contents("php://input"), true); // true-val → asszociatív tömb
    $reset_token = $data["reset_token"];
    $pw1 = $data["pw1_reset"];
    $pw2 = $data["pw2_reset"];

    if ($pw1 !== $pw2) {
        echo json_encode(
            [
            "success" => false,
            "connecting_error" => false, 
            "msg" => "A jelszavak<br>nem egyeznek!"
            ]
        );
        exit;
    }
    else if (strlen($pw1) <5){
        echo json_encode(
            [
            "success" => false,
            "connecting_error" => false, 
            "msg" => "Túl rövid jelszó"
            ]);
        exit;
    }
    else if (!preg_match("/[^a-zA-Z0-9]/", $pw1)){
        echo json_encode(
            ["success" => false,
            "connecting_error" => false, 
            "msg" => "Különleges karakter<br>szükséges!"
            ]);
        exit;
    }
    else if ($pw1 === "1234!" || $pw1 === "4321!" || $pw1 === "aaaa!" || $pw1 === "asdf!") {
        echo json_encode(
            ["success" => false,
            "connecting_error" => false, 
            "msg" => $pw1. "<br> NEM jelszó!"
            ]);
        exit;
    }
    else {
        $password = $pw1;
    }

    $conn->set_charset("utf8mb4");

    //SELECT user_id FROM tokens WHERE token = '026047' AND type = 'password_reset' AND expires_at < NOW(); 

    try {
        $stmt = $conn->prepare("SELECT user_id FROM tokens WHERE token = ? AND type = 'password_reset' AND expires_at > NOW()");
        $stmt->bind_param("s", $reset_token);
        $stmt->execute();

        $result = $stmt->get_result();
        $token = $result->fetch_assoc();
        if ($token === null) {
            echo json_encode(
                [
                    "success" => false,
                    "connecting_error" => false, 
                    "msg" => "Érvénytelen<br>vagy lejárt reset kód!"
                ]
            );
            exit;
        }
        else {
            $stmt -> close();
            $stmt = $conn->prepare("UPDATE users SET password_hash = sha2(?, 256), created_at = now() WHERE user_id = ?");
            $stmt->bind_param("si", $password, $token["user_id"]);
            $stmt->execute();

            echo json_encode(
            [   
                "success" => true, 
                "connecting_error" => false,
                "msg" => "Sikeres jelszócsere!"
            ]
            );
        }

    } 
    catch (mysqli_sql_exception $sql_ex) {
  
        echo json_encode([
            "success" => false,
            "connecting_error" => false,
            "msg" => $sql_ex->getMessage()
        ]);
        exit;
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

        exit;
    }
?>