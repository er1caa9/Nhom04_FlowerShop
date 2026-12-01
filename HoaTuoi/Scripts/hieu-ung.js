// Nút "lên đầu trang" (hiện khi cuộn xuống quá 300px)
(function () {
    var btn = document.createElement("button");
    btn.id = "len-dau";
    btn.type = "button";
    btn.title = "Lên đầu trang";
    btn.textContent = "↑";
    btn.onclick = function () { window.scrollTo({ top: 0, behavior: "smooth" }); };
    document.body.appendChild(btn);

    function kiemTra() { btn.classList.toggle("hien", window.scrollY > 300); }
    window.addEventListener("scroll", kiemTra, { passive: true });
    kiemTra();
})();
