<?php
    require_once "php_config.php";
    $token = $_GET["is_verified"];
    //echo($token);
    
    try {
        //throw new mysqli_sql_exception("Szimulált adatbázis hiba!");
        $conn = mysqli_connect($servername, $username, $password, $dbname, $port);
    }
    catch (mysqli_sql_exception $sql_ex) {
        echo($sql_ex);
    }

    try {

        // A $conn->query() közvetlenül lefut, nem kell hozzá execute() vagy close()
        $conn->query("DELETE FROM tokens WHERE type = 'first_login' AND expires_at <= NOW()");

        $stmt_check = $conn->prepare("select user_id from tokens where token = ? and type = 'first_login'");
        $stmt_check->bind_param("s", $token);
        $stmt_check->execute();
        $result = $stmt_check->get_result();
        $user = $result->fetch_assoc();
        $stmt_check->close();
        //echo($user["user_id"]);
       
        if ($user) {
            $stmt_updadate = $conn->prepare("update users set is_verified = 1 where user_id = ?");
            $stmt_updadate->bind_param("i", $user["user_id"]);
            $stmt_updadate->execute();
            $stmt_updadate-> close();

            $stmt_delete = $conn->prepare("delete from tokens where user_id = ? and type = 'first_login'");
            $stmt_delete->bind_param("i", $user["user_id"]);
            $stmt_delete->execute();
            $stmt_delete-> close();

?>
            <!DOCTYPE html>
            <html lang="hu">
            <head>
                <meta charset="UTF-8">
                <meta name="viewport" content="width=device-width, initial-scale=1.0">
                <title>Sikeres hitelesítés</title>
                <style>
                    body{ font-family: 'Anta', 'Gill Sans', 'Gill Sans MT', Calibri, 'Trebuchet MS', sans-serif; 
                                    background-color: radial-gradient(ellipse at -5% 50%,
                                        rgba(25, 182, 176, 0.42), transparent 34%),
                                        radial-gradient(ellipse at 105% 55%,
                                        rgba(25, 182, 176, 0.38), transparent 34%), #edf4fa;
                                    display: flex; justify-content: center; align-items: center; height: 100vh; margin: 0;
                        }
                    .card { background: rgba(255, 255, 255, 0.96); padding: 30px; border-radius: 22px; box-shadow: 0 12px 35px rgba(20, 45, 70, 0.13); text-align: center; max-width: 400px; }
                    h1 h1 {font-size: 50px; color: #113847; text-shadow: 0 2px 4px rgba(20, 45, 70, 0.12), 0 0 25px rgba(25, 182, 176, 0.45); margin-bottom: 10px;}
                    p {color: #113847; line-height: 1.5; }
                </style>
            </head>
            <body>
                <div class="card">
                    <h1>Sikeres megerősítés!</h1>
                    <p>Az e-mail-címedet sikeresen megerősítetted. Most már bejelentkezhetsz a fiókodba.</p>
                </div>
            </body>
            </html>
<?php 
        }
        else {
?>
            <!DOCTYPE html>
            <html lang="hu">
            <head>
                <meta charset="UTF-8">
                <meta name="viewport" content="width=device-width, initial-scale=1.0">
                <title>Sikeres hitelesítés</title>
                <style>
                    body{ font-family: 'Anta', 'Gill Sans', 'Gill Sans MT', Calibri, 'Trebuchet MS', sans-serif; 
                                    background-color: radial-gradient(ellipse at -5% 50%,
                                        rgba(25, 182, 176, 0.42), transparent 34%),
                                        radial-gradient(ellipse at 105% 55%,
                                        rgba(25, 182, 176, 0.38), transparent 34%), #edf4fa;
                                    display: flex; justify-content: center; align-items: center; height: 100vh; margin: 0;
                        }
                    .card { background: rgba(255, 255, 255, 0.96); padding: 30px; border-radius: 22px; box-shadow: 0 12px 35px rgba(20, 45, 70, 0.13); text-align: center; max-width: 400px; }
                    h1 h1 {font-size: 50px; color: #113847; text-shadow: 0 2px 4px rgba(20, 45, 70, 0.12), 0 0 25px rgba(25, 182, 176, 0.45); margin-bottom: 10px;}
                    p {color: #113847; line-height: 1.5; }
                </style>
            </head>
            <body>
                <div class="card">
                    <h1>Hiteleséstes nem lehetséges</h1>
                    <p>Lejárt vagy nem létező token. </p>
                </div>
            </body>
            </html>
<?php      
        }
    }
    
    catch (mysqli_sql_exception $sql_ex) {
        echo($sql_ex);
    }

    finally {
    /* Ez a rész MINDENKÉPPEN lefut (siker és hiba esetén is)
    megvizsgáljuk először, hogy létezik-e a $stmt és $conn változó, 
    mielőtt bezárnánk őket, mert különben hibát dobna, 
    ha a try blokkban nem jött volna létre a kapcsolat vagy a prepared statement. */
    
        if (isset($conn)) {
            $conn->close();
        }
        exit;
    }

?>