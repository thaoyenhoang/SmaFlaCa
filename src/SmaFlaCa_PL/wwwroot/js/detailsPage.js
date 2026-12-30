

document.getElementById("confirmDeleteDeck").addEventListener("click", function () {
    const id = this.dataset.id;
    document.getElementById("selectedDeckId").value = id;
    document.getElementById("submitDeleteDeck").click()
});

const deleteCardButtons = document.getElementsByClassName("confirmDeleteCard")
for (const button of deleteCardButtons) {
    button.addEventListener("click", function () {
        const id = this.dataset.id;
        document.getElementById("selectedCardId").value = id;
        document.getElementById("submitDeleteCard").click();
    });
}



// Example starter JavaScript for disabling form submissions if there are invalid fields
(() => {
    'use strict'

    // Fetch all the forms we want to apply custom Bootstrap validation styles to
    const forms = document.querySelectorAll('.needs-validation')

    // Loop over them and prevent submission
    Array.from(forms).forEach(form => {
        form.addEventListener('submit', event => {
            if (!form.checkValidity()) {
                event.preventDefault()
                event.stopPropagation()
            }

            form.classList.add('was-validated')
        }, false)
    })
})()