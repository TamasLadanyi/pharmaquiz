/*----------------------------------------------------------------------------------------------------
  ||||||||||||||||||||||||||||| login ||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||
  ----------------------------------------------------------------------------------------------------
  action: login_form onsubmit
  function: login(email, password) 
  
  */

document.getElementById("login_form").onsubmit = function(event) {
    event.preventDefault()
    document.getElementById("log_msg_div").classList.remove("show")
    document.getElementById("onlog_error_btn").classList.remove("show")


    const email = document.getElementById("email_log").value.trim();
    const password = document.getElementById("pw_log").value.trim();
    login(email, password);
}

let reload_confirmed = true;

async function login(email, password) {

    const msg_div = document.getElementById("log_msg_div");
    const msg_text = document.getElementById("log_msg");
    const error_btn = document.getElementById("onlog_error_btn");
    const calendar_btn = document.getElementById("calendar_btn");
    const calendar_content =  document.getElementById("calendar_content");
    
    try {
        const response = await fetch("./login_async_js.php", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({       
                email: email,
                password: password,
            })
        });
        const data = await response.json();
        console.dir(data);

        if (!data.success && data.connecting_error === true) {
            msg_div.classList.add("show");
            msg_text.innerHTML = "Adatbázis kapcsolódási hiba!";
            return;
        }
        else if (!data.success && data.connecting_error === false) {
            msg_div.classList.add("show");
            msg_text.innerHTML = "Sikertelen</br>bejelentkezés!";
            error_btn.classList.add("show")
            error_btn.innerHTML = "Emlékeztető</br>email küldése";
            error_btn.classList.add("submit-button");
            return;
        }
        else {
            console.log("Sikeres bejelentkezés");
            console.dir(data);
            sessionStorage.setItem("authToken", data.token);
            sessionStorage.setItem("expiresAt", data.token_expires_at);
            sessionStorage.setItem("createdAt", data.token_created_at);
            sessionStorage.setItem("firstName", data.firstName);
            sessionStorage.setItem("userID", data.userID);

            msg_div.classList.add("show");
            msg_text.innerHTML =   "Hello " + data.firstName;
            msg_text.classList.add("show");
            //document.getElementById("li_login").classList.add("hidden"); // Eltávolítja a href attribútumot, hogy ne lehessen újra megnyitni a bejelentkezési oldalt
        
            // átdon am a vizsga oldalra, és megváltoztatja a navbarban a bejelentkezés gombot vizsga gombra, ami a vizsga oldalra mutat
            setTimeout(function() {
                set_display("exam_page");
                document.getElementById("nav_login").setAttribute("href", "#exam_page");
                document.getElementById("nav_login").innerHTML = "Vizsga"
            }, 1000);

            console.log("Start date:", data["result_exam_period"]["start_date"]);

            const exam_start_str = data["result_exam_period"]["start_date"]; // A vizsga kezdő dátuma a szerverről, sztring formátumban
            const exam_end_str = data["result_exam_period"]["end_date"]; // A vizsga kezdő dátuma a szerverről, sztring formátumban
            const today = new Date();
            const exam_start = new Date(exam_start_str); // date objektumra kovertálás
            const exam_end = new Date(exam_end_str);
            exam_start.setHours(0, 0, 0, 0); // Beállítja a vizsga kezdőidejét a nap elejére
            exam_end.setHours(23, 59, 59, 999);
            console.log("Start date objektum:", exam_start);
            
            calendar_btn.classList.add("show");
            calendar_content.innerHTML = "";
            const h5_Hint = document.querySelector("#calendar h5");
            h5_Hint.innerHTML = "";

            const exam_period = document.getElementById("exam_period");
          

            if (today >= exam_start && today <= exam_end) {
                  exam_period.innerHTML = "A vizsga elérhető: " + exam_start_str + " - " + exam_end_str + " között <br> Ebben az időszakban a próbálkozásk száma:" + data["result_exam_period"]["current_max_attempts"];
            } else if (today < exam_start) {
                exam_period.innerHTML = "A vizsgaidőszak még nem kezdődött el. <br> Kezdés:" + exam_start_str + "<br>  Összesen " + data["result_exam_period"]["current_max_attempts"] + " próbálkozás van gyakorlásra.";
            } else {
                exam_period.innerHTML = "A vizsgaidőszak már lezárult. <br> Az utolsó időpont a "+ exam_end_str + " volt.";
                //document.getElementById("start_quiz_btn").disabled = true;
            }
        }

    } 

    catch (error) {
        msg_div.classList.add("visible");
        if (error instanceof TypeError) {
            console.error("Hálózati hiba:", error.message);
            msg_text.innerHTML = "Internetkapcsolat <br> vagy a szerver hiba.";
        } else if (error instanceof SyntaxError) {
            console.error("JSON parsolási hiba:", error.message);
            msg_text.innerHTML = "A szerver hibás formátumú<br>választ küldött.";
        } else {
            console.error("Egyéb hiba:", error.message);
            msg_text.innerHTML = error.message; 
        }
    }
}

/*----------------------------------------------------------------------------------------------------
  ||||||||||||||||||||||||||||| Request of the password reset|||||||||||||||||||||||||||||||||||||||||
  ----------------------------------------------------------------------------------------------------
  action: onlog_error_btn click -> if login fail
    function: sendPasswordReminder(email)
  */


document.getElementById("onlog_error_btn").addEventListener("click", async function() {
    const email = document.getElementById("email_log").value.trim();

    /*if (!email) {
        alert("Kérjük, add meg az email címedet az emlékeztető küldéséhez!");
        return;
    }*/

    document.getElementById("log_msg").innerHTML = "Ellenőrzés,<br>türelem!";
    sendPasswordReminder(email);
});

async function sendPasswordReminder(email) {
    const msg_text = document.getElementById("log_msg");
    
    try {
        const response = await fetch("./get_token_reset2pass.php", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ email: email })
        });

        const data = await response.json();

        if (data.success) {
            msg_text.innerHTML = `Emlékeztető<br>email elküldve!`;
            setTimeout(() => {
                document.getElementById("flip").checked = true
                }, 2500)
                
            document.querySelector("#card .login h2").innerHTML = "Ellenőrizd kérlek az email fiókodat a jelszó visszaállításához!";
            
            document.getElementById("flip-hint-back-h3").innerHTML = "Reset után kattints<br> ide a bejelenkezéshez!";

            // Meg kell vizsgálni hogy melyik form létezik a DOM-ban, mert a regisztráció után a reset form jön létre, és a reg_form már nem létezik
            const targetForm = document.getElementById("reg_form") || document.getElementById("reset_form");
                      
            if (targetForm) {               
                targetForm.outerHTML =`<form id="reset_form" class="login">
                                            <div class="form" >
                                                <input type="text" autocomplete="reset token" id="reset_token" pattern="\\d{6}" maxlength="6" name="reset_token" placeholder=" " required/>
                                                <label for="reset_token">reset kód (6 számjegy)</label>
                                            </div>

                                            <div>
                                                <fieldset>
                                                    <legend>Minimum 4 karakter + 1 speciális</legend>
                                                    <div class="form">
                                                        <input type="password" id="pw1_reset" name="pw1-reset" placeholder=" " required>
                                                        <label for="pw1">Jelszó</label>
                                                    </div>
                                                    <div class="form">
                                                        <input type="password" id="pw2_reset" name="pw2-reset" placeholder=" " required>
                                                        <label for="pw2">Jelszó megerősítése</label>
                                                    </div>
                                                </fieldset>
                                            
                                                <div id = btn_reset_msg_div>
                                                    <button type="submit" class="submit-button">Jelszó beállítása</button>
                                                    <!-- visszajelző msg box -->
                                                    <div id="reset_msg_div" style = "display: flex; flex-direction: row;"> 
                                                        <p id="reset_msg"></p>
                                                    </div>
                                                </div>
                                            </div>
                                        </form>`;
            } 
        }
        else {
            msg_text.innerHTML = data.msg;
        }
    } 
    catch (error) {
        console.error("Hiba:", error);
        msg_text.innerHTML = "Hálózati<br>hiba történt!";
    }
}

/*----------------------------------------------------------------------------------------------------
  ||||||||||||||||||||||||||||| Password reset ||||||||||||||||||||||||||||||||||||||||||||||||||||||||
  ----------------------------------------------------------------------------------------------------
  action: reset_form onsubmit
  function: reset_pw(pw1_reset, pw2_reset, reset_token)
  */

document.addEventListener("submit", async function(event) {
    // egy álltalános figyelés kell mert a reset form még nem létezik a DOM-ban, csak a regisztráció után jön létre

    if (event.target && event.target.id === "reset_form") {
        event.preventDefault();

        const reset_token = document.getElementById("reset_token").value;
        const pw1_reset = document.getElementById("pw1_reset").value.trim();
        const pw2_reset = document.getElementById("pw2_reset").value.trim();
        
        document.getElementById("reset_msg").innerHTML = "Ellenőrzés,<br>türelem!";

        reset_pw(pw1_reset, pw2_reset, reset_token);
    }
});

async function reset_pw(pw1_reset, pw2_reset, reset_token) {
    const reset_msg_div = document.getElementById("reset_msg_div");
    const reset_msg = document.getElementById("reset_msg");
    
    try {
        const response = await fetch("./reset_pass.php", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({       
                pw1_reset: pw1_reset,
                pw2_reset: pw2_reset,
                reset_token: reset_token
            })
        })

        const data = await response.json();

        reset_msg.classList.add("log_msg");
        reset_msg.innerHTML = data.msg;
        
 
    }
    catch (error) {
        console.error("Hiba:", error);
        reset_msg.innerHTML = "Hálózati<br>hiba történt!";
    }
}