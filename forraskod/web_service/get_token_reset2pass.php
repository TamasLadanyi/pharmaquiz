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
                "msg" => "Adatbázis</br>elérhetetlen!"
            ]
        );
        exit;
    }

    $conn->set_charset("utf8mb4");

    header("Content-Type: application/json; charset=utf-8");
    // JSON body beolvasása (nem $_POST, mert fetch JSON-t küld!)
    $data = json_decode(file_get_contents("php://input"), true);
    $user_email = $data["email"];

    
        /*select user_id from users where email = 'test@test.hu';*/
    try {
        $stmt = $conn->prepare("SELECT user_id FROM users WHERE email = ?");
        $stmt->bind_param("s", $user_email);
        $stmt->execute();
        $result = $stmt->get_result();
        $user = $result->fetch_assoc();

        if ($user === null) {
            echo json_encode(
                [
                    "success" => false,
                    "connecting_error" => false, 
                    "msg" => "Nincs ilyen<br>felhasználó!"
                ]
            );
            exit;
        }
    }
    catch (mysqli_sql_exception $sql_ex) {
        echo json_encode(
            [
                "success" => false,
                "connecting_error" => true,
                "conn_msg" => "Adatbázis</br>hiba!"
            ]
        );
        exit;
    }
    
    $token_life_time = 5; // Token élettartama percben
    date_default_timezone_set("Europe/Budapest");
    $token_expires_at = date("Y-m-d H:i:s", strtotime("+".$token_life_time." minute"));

    // Véletlenszerű 6 számjegyű kód generálása, str_pad garantálja a 6 számjegyet, felölti 0-val balról, ha szükséges
    $token_reset_pass = str_pad(random_int(0, 999999), 6, '0', STR_PAD_LEFT);
    $token_created_at = date("Y-m-d H:i:s");

    // A $conn->query() közvetlenül lefut, nem kell hozzá execute() vagy close()
    $conn->query("DELETE FROM tokens WHERE type = 'password_reset' AND expires_at <= NOW()");

    /* Töröljük a lejárt jelszó visszaállító tokeneket az adott felhasználóhoz: $conn->prepare("DELETE FROM tokens Where user_id = ? AND type = 'password_reset' AND expires_at > NOW()");
    $stmt = $conn->prepare("DELETE FROM tokens Where user_id = ? AND type = 'password_reset' ");
    $stmt->bind_param("i", $user["user_id"]);
    $stmt->execute();
    $stmt-> close();
    */


    $stmt = $conn->prepare("INSERT INTO tokens (user_id, token, type, expires_at, created_at)
                            VALUES (?, ?, 'password_reset', ?, ?)");
    $stmt->bind_param("isss", $user["user_id"], $token_reset_pass, $token_expires_at, $token_created_at);
    $stmt->execute();
    //throw new mysqli_sql_exception("Szimulált adatbázis hiba!");
    $stmt = $conn->prepare("SELECT * FROM users WHERE email = ? AND password_hash = SHA2(?, 256)");
    $stmt->bind_param("ss", $email, $password);
    $stmt->execute();

    $result = $stmt->get_result();
    $user = $result->fetch_assoc();

    require 'PHPMailer/src/Exception.php';
    require 'PHPMailer/src/PHPMailer.php';
    require 'PHPMailer/src/SMTP.php';

    use PHPMailer\PHPMailer\PHPMailer;
    use PHPMailer\PHPMailer\Exception;

    require 'php_config.php';

    $mail = new PHPMailer(true);

    try {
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
        $mail->setFrom($email_sender, 'Rendszerüzenet');
        $mail->addAddress($user_email); 

        // Tartalom
        $mail->isHTML(true);
        $mail->CharSet = 'UTF-8';
        $mail->Subject = 'Jelszó visszaállító kód';
        $mail->Body    = "
                        <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px; background-color: #f9f9f9;'>
                            <h2 style='color: #333333; text-align: center;'>Jelszó visszaállítása</h2>
                            <p style='color: #555555; font-size: 15px; line-height: 1.5;'>
                                Kedves Felhasználó!
                            </p>
                            <p style='color: #555555; font-size: 15px; line-height: 1.5;'>
                                Kérés érkezett a fiókodhoz tartozó jelszó visszaállítására. Az alábbi ellenőrző kód segítségével állíthatod be az új jelszavadat:
                            </p>
                            
                            <div style='text-align: center; margin: 25px 0;'>
                                <span style='display: inline-block; font-size: 24px; font-weight: bold; letter-spacing: 4px; color: #007bff; background-color: #e9f2ff; padding: 12px 24px; border-radius: 6px; border: 1px dashed #007bff;'>
                                    {$token_reset_pass}
                                </span>
                            </div>

                            <p style='color: #777777; font-size: 13px; line-height: 1.4;'>
                                A kód <strong>15 percig</strong> érvényes. Ha nem te kérted a jelszó visszaállítását, kérjük, hagyd figyelmen kívül ezt az e-mailt!
                            </p>
                            <hr style='border: none; border-top: 1px solid #e0e0e0; margin: 20px 0;'>
                            <p style='color: #999999; font-size: 12px; text-align: center;'>
                                Ez egy automatikus üzenet, kérjük, ne válaszolj rá.
                            </p>
                        </div>
                        ";

        $mail->send();
        echo json_encode(['success' => true]);
        } 

    catch (Exception $e) 
        {
        echo json_encode(['success' => false, 'error' => $mail->ErrorInfo]);
        }


    /*
    echo json_encode(
        [
            "success" => true,
            "connecting_error" => false, 
            "msg" => $email
        ]
    );
    */


?>