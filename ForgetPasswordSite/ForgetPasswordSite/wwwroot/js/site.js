
    // Gradient arka plan (aynı şekilde kalıyor)
    document.addEventListener("DOMContentLoaded", function () {
        const colors = [
    [238, 119, 82],
    [231, 60, 126],
    [35, 166, 213],
    [35, 213, 171]
    ];
    let step = 0;
    const colorIndices = [0, 1, 2, 3];
    const gradientSpeed = 0.007;

    function updateGradient() {
            if (!document.body) return;

    const c0_0 = colors[colorIndices[0]];
    const c0_1 = colors[colorIndices[1]];
    const c1_0 = colors[colorIndices[2]];
    const c1_1 = colors[colorIndices[3]];

    const istep = 1 - step;
    const r1 = Math.round(istep * c0_0[0] + step * c0_1[0]);
    const g1 = Math.round(istep * c0_0[1] + step * c0_1[1]);
    const b1 = Math.round(istep * c0_0[2] + step * c0_1[2]);
    const color1 = `rgb(${r1}, ${g1}, ${b1})`;

    const r2 = Math.round(istep * c1_0[0] + step * c1_1[0]);
    const g2 = Math.round(istep * c1_0[1] + step * c1_1[1]);
    const b2 = Math.round(istep * c1_0[2] + step * c1_1[2]);
    const color2 = `rgb(${r2}, ${g2}, ${b2})`;

        document.body.style.background = `linear-gradient(to right, ${color1}, ${color2})`;
        document.querySelectorAll(".password-input").forEach(input => {
            input.addEventListener("focus", function () {
                this.style.boxShadow = `linear-gradient(to right, ${color1}, ${color2})`;
            });

            input.addEventListener("blur", function () {
                this.style.boxShadow = "none"; // Odaktan çıkınca highlight kaldır
            });
        });

    step += gradientSpeed;
            if (step >= 1) {
        step %= 1;
    colorIndices[0] = colorIndices[1];
    colorIndices[2] = colorIndices[3];
    colorIndices[1] = (colorIndices[1] + Math.floor(1 + Math.random() * (colors.length - 1))) % colors.length;
    colorIndices[3] = (colorIndices[3] + Math.floor(1 + Math.random() * (colors.length - 1))) % colors.length;
            }
        }

    setInterval(updateGradient, 30);
    });

    // SweetAlert2 ile şifre doğrulama
    document.getElementById('changePasswordForm').addEventListener('submit', function (e) {
        const newPassword = document.getElementById('newPassword').value;
    const confirmPassword = document.getElementById('confirmPassword').value;

    if (newPassword.length < 6 || newPassword.length > 20) {
        e.preventDefault();
    Swal.fire({
        icon: 'error',
    title: 'Geçersiz Şifre',
    text: 'Şifre 6-20 karakter arasında olmalıdır.'
            });
    return;
        }

    if (newPassword !== confirmPassword) {
        e.preventDefault();
    Swal.fire({
        icon: 'error',
    title: 'Şifreler Uyuşmuyor',
    text: 'Yeni şifre ve tekrar şifresi aynı olmalıdır.'
            });
    return;
        }
    });




