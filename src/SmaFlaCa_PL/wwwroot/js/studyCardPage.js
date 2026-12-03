
//Flip card
 const cards = document.querySelectorAll(".flashcard-content");

 cards.forEach(card => {
     card.addEventListener("click", function () {
        card.classList.toggle("show");
    })
});

//Move to next card
    const ratingButtons = document.querySelectorAll(".nextCardButton");
    const progress = document.getElementById("cardProgress");
    const feedbackForm = document.getElementById("feedbackForm");
    const submitFeedbackButton = document.getElementById("submitFeedback");


    let currentIndex = 0;

    ratingButtons.forEach(button => {
        button.addEventListener("click", () => {
            const currentCard = cards[currentIndex];
            const cardId = currentCard.querySelector(".flashcard-front").dataset.id;

            updateCardRating(cardId, button.dataset.rating);

            currentCard.hidden = true;
            currentIndex++;

            if (currentIndex < cards.length) {
                cards[currentIndex].hidden = false;
                progress.textContent =
                    `Card ${currentIndex + 1} of ${cards.length}`;
            } else {
                progress.textContent = "You’ve reviewed all the cards!";
                ratingButtons.forEach(button => {
                    button.hidden = true;
                });
            }
            
            
        });
    });

 function updateCardRating(cardId, rating) {
     document.getElementById("ratedCardId").value = cardId;
     document.getElementById("cardRating").value = rating;
     submitFeedbackButton.click();
 }
feedbackForm.addEventListener("submit", async function (event) {
    event.preventDefault();

    try {
        const result = document.getElementById("result");
        const response = await fetch(feedbackForm.action, {
            method: "POST",
            body: new FormData(feedbackForm)
        });

        if (!response.ok) {
            result.textContent = data.message ?? "Could not save feedback.";
            return;
        }
        feedbackForm.reset();
    } catch {
        result.textContent = "The request could not be completed.";
    }
});
