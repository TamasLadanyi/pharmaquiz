/*----------------------------------------------------------------------------------------------------
  ||||||||||||||||||||||||||||| Quiz megvalósítása | start_quiz_btn ||||||||||||||||||||||||||||||||||
  ----------------------------------------------------------------------------------------------------*/


// ---------------------------- egy általános Fetch ami alapból tartalmazza a tokent ----------------------------
function authPostFetch(url, bodyData = null) {
    const token = sessionStorage.getItem("authToken");

    const package = {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${token}`
        }
    };

    if (bodyData) {
        package.body = JSON.stringify(bodyData);
    }

    return fetch(url, package);
}

//----------------------------------------------------------------------------------------------------------|
// ------------------------ Reagálás a start_quiz_btn-er | időzítő | kérdések kiírása ----------------------|
//----------------------------------------------------------------------------------------------------------|

document.getElementById("start_quiz_btn").addEventListener("click", async function() {
    
    const response  = await authPostFetch("./get_questions.php");
    const data = await response.json();
    
    console.log(data);

    document.getElementById("start_quiz_btn").classList.add("non-active");
    document.querySelector("#terms-container h2").classList.add("non-active");
    document.querySelector("#terms-container p").classList.add("non-active");

    const quiz_container = document.getElementById("quiz_container");

    /* A lenti if ágban megvalósítható volt a 2 hiba kezelése, de a háromra már nem volt elég
        if (!data.success && (data.token_error || data.try_limit_reached)) {
            sessionStorage.clear();

            //conditional expression -al tudunk feltételesen változtatni a hibaüzenetet, attól függően, hogy token hiba vagy próbálkozások számának elérése történt.
            const errorMsg = data.token_error 
                ? "Érvénytelen vagy lejárt token! <br> Kérlek jelentkezz be újra! <br> Az oldal 7 másodperc múlva újratöltődik."
                : `${data.error_msg}<br> Az oldal 7 másodperc múlva újratöltődik és kijelentkeztet!`;

            quiz_container.innerHTML = errorMsg;

            setTimeout(() => {
                window.location.reload();
            }, 7000);

            return;
        }
    */
    // 
    if (!data.success && (data.token_error || data.try_limit_reached || data.exam_period_error)) {
        
        let message = "";

        if (data.token_error) {
            message = "Érvénytelen vagy lejárt token! <br> Kérlek jelentkezz be újra!";
        } else if (data.try_limit_reached) {
            message = `${data.error_msg}<br> Az oldal újratöltődik és kijelentkeztet!`;
        } else if (data.exam_period_error) {
            message = `Szerver válasz: ${data.error_msg}<br> Az oldal újratöltődik és kijelentkeztet!`;
        }

        quiz_container.innerHTML = `<hr> ${message}<br> Az oldal 7 másodperc múlva újratöltődik.`;

        setTimeout(() => {
            window.location.reload();
        }, 7000);

        return;
    }

    exam_period.innerHTML = "Próba száma: " + data.current_submitted_answer_count;

    //----------------------------------------------------------------------------------------------------------|
    // --------------------------------------------- Időzítő  --------------------------------------------------|
    //----------------------------------------------------------------------------------------------------------|

    // 1. Dátumok előkészítése (tiszta Unix időbélyeg alapján)
    const startTimestamp = Number(data.exam_start_time); // Biztosítjuk, hogy szám legyen
    const startTime = new Date(startTimestamp * 1000);
    const endTime = new Date(Number(data.exam_end_time) * 1000); // +3 perc (180 mp)

    // 2. A HTML struktúra beállítása az időzítő indulása ELŐTT (csak egyszer fut le)
    document.getElementById("timer_container").innerHTML = `
        <div id="timer_bar"> 
            <span id="time_content"></span>
        </div>
        <p id="timer_at_end"></p>
    `;
    let reload_confirmed = true;
    // 3. Időzítő indítása
    const timer = setInterval(function () {
        const now = new Date();
        const remaining = endTime - now; // hátralévő idő ms-ban
        const totalTime = endTime - startTime; // teljes időtartam ms-ban

        console.log(remaining, "ms hátra van a kvízből");
        //console.dir(document.getElementById("timer_bar"))
        
        // Ha lejárt az idő
        if (remaining <= 0) {
            clearInterval(timer);
            
            if (reload_confirmed) { 
                sessionStorage.clear();
                localStorage.setItem("section", "login");
                
                const navLogin = document.getElementById("nav_login");
                if (navLogin) {
                    navLogin.setAttribute("href", "#login");
                    navLogin.innerHTML = "Bejelentkezés";
                }
                location.reload();
            }
            return;
        }

        // Százalék kiszámítása a sávhoz (0 és 100% között tartva)
        const percent = Math.max(0, Math.min(100, (remaining / totalTime) * 100));
        document.getElementById("timer_bar").style.width = percent + "%";

        // Idő kijelzése
        const minutes = Math.floor(remaining / 1000 / 60);
        const seconds = Math.floor((remaining / 1000) % 60);

        if (remaining > 10000) {
            document.getElementById("time_content").innerHTML = `${minutes}:${seconds.toString().padStart(2, "0")}`;
            document.getElementById("timer_at_end").innerHTML = "";
        } else {
            document.getElementById("time_content").innerHTML = "";
            //document.getElementById("timer_at_end").innerHTML = "Az idő hamarosan lejár!!!"
            document.getElementById("timer_bar").style.backgroundColor = "red";
        }

    }, 1000);

    //----------------------------------------------------------------------------------------------------------|
    // ---------------------------- A kvíz kérdések és válaszok HTML generálása --------------------------------|
    //----------------------------------------------------------------------------------------------------------|

    let questions_full_Html = `<form id="quiz_master_form" class="quiz-form active">`;

    for (const question of data.questions) {
        //console.log(question);
        const questionid = question.question_id;
        questions_full_Html += `
            <div class="quiz-container">
                <div class="question-container">
                    <h2 class="quiz-question">${question.question_text}</h2>
                </div>
            <div class="options-container">
        `;

        for (const answer of question.answers) {
            questions_full_Html += `
                <label class="quiz-option">
                    <input type="radio" name="${questionid}" value="${answer.answer_id}" required> 
                    ${answer.answer_text}
                </label>
            `;
        } 

        questions_full_Html += `</div>
            </div>
        `;
    } 

    questions_full_Html += `
            <button type="submit" id="submit_quiz_btn" class="submit-button" style = "max-width: 200px">Kvíz kiértékelése</button>
        </form>
    `;

    quiz_container.innerHTML = questions_full_Html;

    //----------------------------------------------------------------------------------------------------------|
    // ------------------------------------ A kvíz beküldése  | kiértékelése -----------------------------------|
    //----------------------------------------------------------------------------------------------------------|

    const quizForm = document.getElementById("quiz_master_form");

    //Egy egyéni popup üzenetablak létrehozása
    function showConfirm() {
        return new Promise(function (value) {
            const pop_up = document.getElementById("confirm_pop_up");
            
            // showModal() letiltja a hátteret, nem lehet másra kattintani.
            pop_up.showModal();

            // Amikor a felhasználó rákattint valamelyik gombra
            pop_up.onclose = function() {
                value(pop_up.returnValue); //visszaadja a gomb értékét, amit később vizsgálni lehet.
            };
        });
    }
    /*
    1. A felhasználó rákattint a "Kvíz kiértékelése" gombra, showConfirm() meghívódik, ami megjelenít egy modális ablakot a felhasználónak.
    3. A felhasználó kiválasztja az "OK" vagy "Mégse" gombot, showConfirm() visszaadja a felhasználó választását (returnValue) a megerosites változóba.
    4. A válaszok összegyűjtése és JSON formátumba alakítása.
    5. A beküldött adatok elküldése a szervernek a get_result.php fájlon keresztül.
    6. A szerver válaszának feldolgozása és a kvíz eredményének megjelenítése.
    7. A felhasználó válaszainak részletes megtekintése a "Válaszok részletesen" gomb segítségével.
    */

    quizForm.addEventListener("submit", async function(event) {
        event.preventDefault(); 

        const megerosites = await showConfirm();
        console.dir(megerosites);

        if (megerosites === "cancel") {
            window.scrollTo({
                top: 0,
                behavior: 'smooth'
            });
            console.log("A beküldés megszakítva a felhasználó által.");
            return;
        }
        
        clearInterval(timer);
        reload_confirmed = false;  //Ez a kapcsoló hogy beadás után ne legyen oldal újratöltés azaz kijelentkeztetés az időzítőben.
        console.log("reload_confirmed:", reload_confirmed);
   
        const radioButtons = quizForm.querySelectorAll('input[type="radio"]');

        let answers_object = {};
        answers_object["userID"] = sessionStorage.getItem("userID"); // a felhasználó hozáadása a beküldendő objektumhoz

        let answer_list = [] //
        for (const radio of radioButtons) {
            if (radio.checked) {
                answer_list.push(radio.value);
            }
        }
        answers_object["answers"] = answer_list;  // a válaszok hozáadása a beküldendő objektumhoz, lista formában.
        console.log("object:",answers_object)
        
        const answer_json = JSON.stringify(answers_object);
        quiz_container.innerHTML ="";
        document.getElementById("timer_container").classList.add("hidden");
                
        const response = await authPostFetch("./get_result.php", {
            body: answer_json
        });

        const data = await response.json();
        console.log(data);
        if (!data.success && data.time_expired) {
            quiz_container.innerHTML = "Az idő lejárt! A kvíz kiértékelése nem lehetséges! </br> Kérlek jelentkezz be újra! </br> Az oldal 10 másodperc múlva újratöltődik.";
            setTimeout(() => {
                window.location.reload();
            }, 10000);
        };
        
        const result_data = data.test_results
        const wide_result_data = data.wide_table
        //console.log(data["is_it_exam_period"]);
        
        quiz_container.innerHTML = ` 
        <div id="quiz_result_container">
            <div class = "quiz-container-no-transition">
                <h2 class="quiz-question">A kvíz kiértékelése</h2>
                <p>Összes kérdés: ${result_data["count_of_answers"]}<br>
                Helyes válaszok: ${result_data["total_correct"]}<br>
                Helyes válaszok aránya: ${result_data["success_rate_percentage"]} %
                </p>
                <p>
                    ${result_data["success_rate_percentage"] < 50 
                    ? `<span style="background-color: red; color: white; padding: 2px 6px; border-radius: 4px;"> Sajnos nem sikerült a vizsga</span>,`
                    : `<span style="background-color: green; color: white; padding: 2px 6px; border-radius: 4px;">Gratulálok! Sikeres lett a vizsga!</span>`}
                    ${data["is_it_exam_period"] === true
                    ? `<br> Vizsga időszakban a probálkozások száma limitált, ennyi lehetőség van még: ${data["try_limit"] - data["submitted_answer_count"]} `
                    : `<br> Gyakorló időszak, próbáld újra. ${data["try_limit"] - data["submitted_answer_count"]} lehetőség maradt!` }                   
                </p>
            </div>

            <div>
                <button class="submit-button" onclick="window.location.reload()">Kilépés</button>
            </div>

            <div class = "quiz-container-no-transition" style="max-width: 800px">
                <h2>Válaszok részletesen</h2> 
                <button id="details_btn" class="submit-button">Válaszok részletesen</button>
                <div id="quiz_details_container" class="quiz-details" style= "display:flex;gap: 20px;flex-direction: column;"></div>
            </div>
        </div>`;
        //amikor ki lett rajzolva az eredmény, automatikusan felgörgetem az ablakot
        window.scrollTo({
            top: 0,
            behavior: 'smooth' // Finom, animált görgetés
        });

        /* A kiértékelést is az async-ron fügvényen belül kell hiszen a szerver válasza után írodik csak ki a details_btn gomb, 
        ezért a gomb eseménykezelőjét is itt kell definiálni, 
        hogy a gomb létezzen már amikor az eseménykezelőt hozzárendeljük.*/
        document.getElementById("details_btn").onclick = function(event) {
            event.preventDefault();
            
            const quiz_details_container = document.getElementById("quiz_details_container")
            const details_btn = document.getElementById("details_btn")

            if (quiz_details_container.classList.contains("open")) {
              
                quiz_details_container.classList.remove("open");
                details_btn.innerHTML = "Válaszok részletesen";
                
                setTimeout(() => {
                    quiz_details_container.innerHTML = "";
                }, 500);
            }
            else {
                let result_details_full_Html = ``;

                for (const row of wide_result_data) {
                    const question_text = row.question_text;
                    const answer_text = row.answer_text;
                    const is_correct = row.is_correct;
                    const explain = row.explain;
                    const result = `<div > A válasz ${is_correct
                        ? `<span style="background-color: green; color: white; padding: 2px 6px; border-radius: 4px;"> Helyes </span> </div>` 
                        : `<span style="background-color: red; color: white; padding: 2px 6px; border-radius: 4px;"> Hibás </span> <br>Magyarázat:<br> ${explain}</div>`
                        }`;
                    result_details_full_Html += `
                        <div class = "quiz-container-no-transition"> 
                            <h4>A kérdés:</h4> 
                            <p>${question_text}</p> 
                            <h4>Adott válasz:</h4> 
                            <p>${answer_text}</p>
                            ${result} 
                        </div>
                    `;
                }
                quiz_details_container.innerHTML = result_details_full_Html;

                quiz_details_container.classList.add("open");
                details_btn.innerHTML = "Elrejtés";

               /* setTimeout(() => {
                    quiz_details_container.scrollIntoView({ 
                        behavior: "smooth",
                        block: "end"
                    });
                }, 350)*/                
            };
        };
    });
});
