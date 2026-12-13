<?php

    //Ha get methodda szólítják meg a php filet, lekezeljük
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
    $last_name = $data["last_name"];
    $first_name = $data["first_name"];
    $username = $data["username"];
    $email = $data["email"];
    $pw1 = $data["pw1"];
    $pw2 = $data["pw2"];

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
    //$password_hash = password_hash($password, PASSWORD_DEFAULT);

    if (!filter_var($email, FILTER_VALIDATE_EMAIL)) {
        echo json_encode(
            [
            "success" => false,
            "connecting_error" => false,
            "msg" => "Érvénytelen email!"
            ]);
        exit;
    }

    $conn->set_charset("utf8mb4");
    //INSERT INTO users (last_name, first_name, username, email, password_hash)
    //VALUES ("dfg", "dsfsdf", "dsfsdf", "sdf@sdfsdf.com", SHA2("sdfdssdf", 256));

    $token_life_time = 1440; // Token élettartama percben (itt egy nap)
    date_default_timezone_set("Europe/Budapest");
    $token_expires_at = date("Y-m-d H:i:s", strtotime("+".$token_life_time." minute"));

    $token_first_login = str_pad(random_int(0, 999999), 6, '0', STR_PAD_LEFT);
    $token_created_at = date("Y-m-d H:i:s");
    
    require 'PHPMailer/src/Exception.php';
    require 'PHPMailer/src/PHPMailer.php';
    require 'PHPMailer/src/SMTP.php';

    use PHPMailer\PHPMailer\PHPMailer;
    use PHPMailer\PHPMailer\Exception;

    require 'php_config.php';

    try {
        $stmt = $conn->prepare($sql = "INSERT INTO users (last_name, first_name, username, email, password_hash)
                                VALUES (?, ?, ?, ?, sha2(?, 256))");
        $stmt->bind_param("sssss", $last_name, $first_name, $username, $email, $pw1);
        $stmt->execute();
        $stmt->close();

        $stmt = $conn->prepare("SELECT user_id FROM users WHERE email = ?");
        $stmt->bind_param("s", $email);
        $stmt->execute();
        $result = $stmt->get_result();
        $user = $result->fetch_assoc();
        $user_id = $user["user_id"];
        $stmt->close();

        $stmt = $conn->prepare("INSERT INTO tokens (user_id, token, type, expires_at, created_at)
                                VALUES (?, ?, 'first_login', ? , ?)");
        $stmt->bind_param("isss", $user_id, $token_first_login, $token_expires_at, $token_created_at);
        $stmt->execute();


        $mail = new PHPMailer(true);

        
        // Szerver beállítások
        $mail->isSMTP();
        $mail->Host       = 'smtp.gmail.com';
        $mail->SMTPAuth   = true;
        $mail->Username   = $email_sender;
        $mail->Password   = $email_password; 
        $mail->SMTPSecure = PHPMailer::ENCRYPTION_STARTTLS;
        $mail->Port       = 587;
        $mail->CharSet    = 'UTF-8';

        // Címzettek
        $mail->setFrom($email_sender, 'Megerősítő email az új regisztrációhoz');
        $mail->addAddress($email); 

        // Tartalom
        $mail->isHTML(true);
        $mail->CharSet = 'UTF-8';
        $mail->Subject = 'Megerősítő email az új regisztrációhoz';
        $mail->Body = "
                    <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px; background-color: #f9f9f9;'>
                        <h2 style='color: #333333; text-align: center;'>Megerősítő e-mail az új regisztrációhoz</h2>
                        <p style='color: #555555; font-size: 15px; line-height: 1.5;'>
                            Kedves Felhasználó!
                        </p>
                        <p style='color: #555555; font-size: 15px; line-height: 1.5;'>
                            Ezzel a gombbal tudod megerősíteni az új regisztrációdat a <span style= 'color : red'> Pharmaquiz honlapon </span>:
                        </p>
                        
                        <div style='text-align: center; margin: 25px 0;'>
                            <a href='https://pharmaquiz.duckdns.org/reg_verified.php?is_verified={$token_first_login}' target='_blank' style='display: inline-block; font-size: 18px; font-weight: bold; color: #007bff; background-color: #e9f2ff; padding: 12px 24px; border-radius: 6px; border: 1px dashed #007bff; text-decoration: none;'>
                                Megerősítés
                            </a>
                        </div>

                        <p style='color: #777777; font-size: 13px; line-height: 1.4;'>
                            A kód <strong>egy napig</strong> érvényes. Ha nem te regisztráltál, kérjük, hagyd figyelmen kívül ezt az e-mailt!
                        </p>
                        <hr style='border: none; border-top: 1px solid #e0e0e0; margin: 20px 0;'>
                        <p style='color: #999999; font-size: 12px; text-align: center;'>
                            Ez egy automatikus üzenet, kérjük, ne válaszolj rá.
                        </p>
                    </div>
                ";

            $mail->send();

            echo json_encode(
                [   
                    "success" => true, 
                    "connecting_error" => false,
                    "msg" => "Sikeres regisztráció!<br>A megerősítő e-mailt elküldtük!"
                ]
            );
    } 
    catch (mysqli_sql_exception $sql_ex) {
        switch ($sql_ex->getCode()) {
            case 1062:
                $msg = "Megadott email </br> már foglalt!";
                break;
            case 1048:
                $msg = "Kötelező mező hiányzik!";
                break;
            case 1146:
                $msg = "Nincs ilyen</br>létező tábla!";
                break;
            default:
                $msg = "Szerverhiba, próbáld újra később!";
        }

        echo json_encode([
            "success" => false,
            "connecting_error" => false,
            "msg" => $msg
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