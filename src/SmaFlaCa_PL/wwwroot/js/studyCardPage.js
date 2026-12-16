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

    const cardReviewForm = document.getElementById("cardReviewForm");
    const submitCardReviewButton = document.getElementById("submitCardReview");

    const nextReviewDateForm = document.getElementById("nextReviewDateForm");
    const submitNextReviewDateButton = document.getElementById("submitNextReviewDate");

    const progressFill = document.getElementById("studyProgressFill");
    let currentIndex = 0;
    let reviewedCardsCount = Number(progressFill.dataset.count);

    ratingButtons.forEach(button => {
        button.addEventListener("click", async () => {
            const currentCard = cards[currentIndex];
            const cardId = currentCard.querySelector(".flashcard-front").dataset.id;
            
            try {
                const review = await createCardReview();
                await updateCardRating(cardId, button.dataset.rating, review.reviewId);
                await updateNextReviewDate(review.reviewId);
             
            }
            catch (error) {
                throw new Error("Error occurred while creating card review or updating card rating: " + error.message);
            }

            reviewedCardsCount = currentIndex +1;
            updateStudyProgressBar(reviewedCardsCount);
            
            currentCard.hidden = true;
            currentIndex++;
            showCurrentCard();

        });
    });
document.querySelector("#studyAgainButton")?.addEventListener("click", () => {
    currentIndex = 0;

    document.querySelector(".card-list").hidden = false;
    progressFill.style.width = `0%`;
 
    ratingButtons.forEach(button => {
        button.hidden = false;
    });

    completionPanel.hidden = true;
    showCurrentCard();
});

function showCurrentCard() {
    if (currentIndex < cards.length) {
        cards[currentIndex].hidden = false;
        progress.textContent = `${currentIndex} / ${cards.length}`;
    }
    else {
        progress.textContent = `${currentIndex} / ${cards.length}`;
        document.querySelector(".card-list").hidden = true;

        ratingButtons.forEach(button => {
            button.hidden = true;
        });

        completionPanel.hidden = false;
    }
}

async function updateCardRating(cardId, rating, reviewId) {
    document.getElementById("ratedCardId").value = cardId;
     document.getElementById("cardRating").value = rating;
     document.getElementById("feedbackReviewId").value = reviewId;
    try {
       
        const response = await fetch(feedbackForm.action, {
            method: "POST",
            body: new FormData(feedbackForm)
        });

        return response.json();
        
    }
    catch (error) {
        throw new Error("Error occurred while updating card rating: " + error.message);
    }
};

async function createCardReview() {
    try {
        const response = await fetch(cardReviewForm.action, {
            method: "POST",
            body: new FormData(cardReviewForm)
        });
        return response.json();
    }
    catch (error) {
        throw new Error("Error occurred while creating card review: " + error.message);
    }
};


async function updateNextReviewDate(reviewId) {
    document.getElementById("nextDateReviewId").value = reviewId;
    try {
        const response = await fetch(nextReviewDateForm.action, {
            method: "POST",
            body: new FormData(nextReviewDateForm)
        });
        return response.json();
    }
    catch (error) {
        throw new Error("Error occurred while updating next review date: " + error.message);
    }
};

function updateStudyProgressBar(reviewedCardsCount) {
    const total = Number(progressFill.dataset.total);

    const percent = total > 0
        ? (reviewedCardsCount / total) * 100
        : 0;

    progressFill.style.width = `${percent}%`;
}

