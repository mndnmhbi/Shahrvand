document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll(".Pproduct-actions").forEach(actions => {
        const plus = actions.querySelector(".plus");
        const minus = actions.querySelector(".minus");
        const value = actions.querySelector(".Qquantity");
        let count = parseInt(value.textContent);

        plus.addEventListener("click", () => {
            count++;
            value.textContent = count;
        });

        minus.addEventListener("click", () => {
            if (count > 1) count--;
            value.textContent = count;
        });
    });
});

document.addEventListener("DOMContentLoaded", function () {

    // پیدا کردن تمام اسلایدرها
    const sliders = document.querySelectorAll(".product-list-area");

    sliders.forEach(sliderArea => {
        const slider = sliderArea.querySelector(".product-list");
        const btnNext = sliderArea.querySelector(".nav-arrow.right");
        const btnPrev = sliderArea.querySelector(".nav-arrow.left");

        if (!slider || !btnNext || !btnPrev) return;

        const step = 300; // مقدار اسکرول هر بار

        btnNext.addEventListener("click", () => {
            slider.scrollBy({ left: step, behavior: "smooth" });
        });

        btnPrev.addEventListener("click", () => {
            slider.scrollBy({ left: -step, behavior: "smooth" });
        });

        // نمایش / عدم نمایش دکمه ها
        function toggleArrows() {
            if (slider.scrollWidth <= slider.clientWidth) {
                btnNext.style.display = "none";
                btnPrev.style.display = "none";
            } else {
                btnNext.style.display = "flex";
                btnPrev.style.display = "flex";
            }
        }

        toggleArrows();
        window.addEventListener("resize", toggleArrows);
    });
});



//دکمه عکس
document.addEventListener("DOMContentLoaded", () => {
    const input = document.getElementById("ImageFile");
    const fileName = document.querySelector(".file-name");

    input.addEventListener("change", () => {
        if (input.files.length > 0) {
            fileName.textContent = input.files[0].name;
        } else {
            fileName.textContent = "هیچ فایلی انتخاب نشده";
        }
    });
});
//search
function goSearch() {
    var input = document.getElementById("headerSearch");
    var q = input.value.trim();

    if (q !== "") {
        window.location.href = "/Products/Search?q=" + encodeURIComponent(q);
        input.value = ""; // 👈 خالی میشه
    }
}

