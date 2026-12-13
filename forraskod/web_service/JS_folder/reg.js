/*----------------------------------------------------------------------------------------------------
  |||||||||||||||||||||||||||||| Regisztráció | reg_form ||||||||||||||||||||||||||||||||||||||||||||
  ----------------------------------------------------------------------------------------------------*/

document.getElementById("reg_form").onsubmit = function(event) {
    event.preventDefault()
    document.getElementById("reg_msg_div").classList.remove("show")

    const last_name = document.getElementById("last_name_reg").value.trim();
    const first_name = document.getElementById("first_name_reg").value.trim();
    const username = document.getElementById("username_reg").value.trim();
    const email = document.getElementById("email_reg").value.trim();
    const pw1 = document.getElementById("pw1_reg").value.trim();
    const pw2 = document.getElementById("pw2_reg").value.trim();
    /*if (pw1 !== pw2) {
        alert("A jelszavak nem egyeznek!");
        return;
    }   
    const password = pw1;*/
    reg(last_name, first_name, username, email, pw1, pw2);
}


async function reg(last_name, first_name, username, email, pw1, pw2) {
    const msg_div = document.getElementById("reg_msg_div");
    const msg_text = document.getElementById("reg_msg");
    const reg_button = document.querySelector("#btn_reg_msg_div button"); // A regisztrációs gombnak nincs ID-je, ezért a querySelector-t lehet használni az eléréséhez.
    
    try {
        const response = await fetch("./reg_async_js.php", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({       
                last_name: last_name,
                first_name: first_name,
                username: username,
                email: email,
                pw1: pw1,
                pw2: pw2
            })
        });
        //front-end hiba kezelése, ha a szerver nem ad vissza 200-as státuszkódot
        if (!response.ok) {
            throw new Error(`HTTP hiba: ${response.status} ${response.statusText}`);
        }

        const response_data = await response.json();
        console.dir(response_data);
        //success = false, connecting_error = true → adatbázis elérhetetlen
        if (!response_data.success && response_data.connecting_error) {
            msg_div.classList.add("show");
            msg_text.innerHTML = response_data.conn_msg;
            return;
            }
        //success = false, connecting_error = false → adatbázis elérhető, de hiba történt a regisztráció során (pl. már létezik a felhasználó)
        else if (!response_data.success && !response_data.connecting_error) {
            msg_div.classList.add("show");
            msg_text.innerHTML = response_data.msg;
            return;
            }
        else {
            console.log("Sikeres regisztráció, email elküldve a felhasználónak.");
            msg_div.classList.add("show");
            reg_button.classList.add("hidden");
            msg_text.innerHTML = response_data.msg
        }
    } 

    catch (error) {
        msg_div.classList.add("show");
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


// ---------------------------- Regisztrációs ürlap bevitel tisztítása. ----------------------------
const reg_form_fields_to_normalize = [
    document.getElementById("last_name_reg"), 
    document.getElementById("first_name_reg")
];

reg_form_fields_to_normalize.forEach(function(field) {
    field.addEventListener("change", function(event) {
        const val = event.target.value;
        if (val.length > 0) {
            const start = event.target.selectionStart;
            event.target.value = val.toLowerCase().replace(/(?:^|\s)\w/g, function(letter) {
                return letter.toUpperCase();
            });
            event.target.setSelectionRange(start, start);
        }
    });
});

//Bevitel trimmelése
const form_fields_to_trim = [
    document.getElementById("email_log"),
    document.getElementById("pw_log"),
    document.getElementById("username_reg"),
    document.getElementById("email_reg"),
    document.getElementById("last_name_reg"), 
    document.getElementById("first_name_reg"), 
    document.getElementById("pw1_reg"),
    document.getElementById("pw2_reg"),

];

form_fields_to_trim.forEach(function(field) {
    field.addEventListener("change",  function(event) {
        event.target.value = event.target.value.trim();
    });
});

//ékezetek eltávolítása, default username generálása
function removeAccents(str) {
    return str.normalize("NFD").replace(/[\u0300-\u036f]/g, "");
}

function updateUsername() {
    const first = removeAccents(document.getElementById("first_name_reg").value).toLowerCase();
    const last = removeAccents(document.getElementById("last_name_reg").value).toLowerCase().substring(0, 1);
    document.getElementById("username_reg").value = (last + "." + first).trim();
    if (document.getElementById("username_reg").value === ".") {
        document.getElementById("username_reg").value = "";
    }
}

document.getElementById("first_name_reg").addEventListener("input", updateUsername);
document.getElementById("last_name_reg").addEventListener("input", updateUsername);

//email mezőben a whitespace-ek eltávolítása
const emailField = document.getElementById("email_reg");
emailField.addEventListener("change", function(event) {
    event.target.value = event.target.value.replace(/\s+/g, "");
});