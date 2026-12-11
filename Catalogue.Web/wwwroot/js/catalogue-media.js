function masquerImageInvalide(image) {
    image.hidden = true;
}

document.addEventListener("error", (event) => {
    if (event.target.matches?.("img[data-product-image]")) {
        masquerImageInvalide(event.target);
    }
}, true);

document.querySelectorAll("img[data-product-image]").forEach((image) => {
    if (image.complete && image.naturalWidth === 0) {
        masquerImageInvalide(image);
    }
});
