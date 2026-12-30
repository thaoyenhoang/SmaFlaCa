document.getElementById("deleteDeckButton").addEventListener("click", function () {

    if (confirm("Do you want to delete this deck permanently? All the flashcards inside this deck will also be deleted") == true) {

        const id = this.dataset.id;

        document.getElementById("selectedDeckId").value = id;
        document.getElementById("submitDeleteDeck").click();

    }

})

document.querySelectorAll(".deleteCardButton").forEach(button => {
    button.addEventListener("click", function () {
        if (!confirm("Do you want to delete this card permanently?")) {
            return;
        }

        document.getElementById("selectedCardId").value = this.dataset.id;
        document.getElementById("submitDeleteCard").click();
    });
});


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