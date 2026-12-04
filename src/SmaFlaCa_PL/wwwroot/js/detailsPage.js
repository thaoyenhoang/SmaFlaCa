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

