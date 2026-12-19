<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DangKy.aspx.cs" Inherits="TasteOfMekong.User.DangKy" %>
<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Đăng ký - TasteOfMekong</title>
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin />
    <link href="https://fonts.googleapis.com/css2?family=Be+Vietnam+Pro:wght@400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.9/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.1/font/bootstrap-icons.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/animate.css/4.1.1/animate.min.css" />
</head>

<body style="margin:0; min-height:100vh; font-family:'Be Vietnam Pro',sans-serif; color:#382E26; background:linear-gradient(135deg,#F8F1E7 0%,#FCF9F4 48%,#F2E8DA 100%); overflow-x:hidden;">
<form id="form1" runat="server">
    <main class="container-fluid" style="min-height:100vh; padding:24px;">
        <div class="row g-0 mx-auto" style="max-width:1120px; min-height:calc(100vh - 48px); background:#FFFFFF; border-radius:30px; overflow:hidden; box-shadow:0 24px 70px rgba(56,46,38,.13);">
            <section class="col-lg-6 d-none d-lg-flex flex-column justify-content-between animate__animated animate__fadeInLeft" style="position:relative; padding:48px; color:#FFFFFF; background:linear-gradient(145deg,#687B53 0%,#526743 100%); overflow:hidden;">
                <div style="position:absolute; width:360px; height:360px; border:1px solid rgba(255,255,255,.13); border-radius:50%; top:-130px; right:-130px;"></div>
                <div style="position:absolute; width:250px; height:250px; border:1px solid rgba(255,255,255,.12); border-radius:50%; bottom:-90px; left:-80px;"></div>
                <a href="TrangChu.aspx" style="position:relative; z-index:1; color:#FFFFFF; text-decoration:none; font-size:1.45rem; font-weight:800; letter-spacing:-.5px;">
                    <i class="bi bi-compass-fill me-2" style="color:#F4D8B8;"></i>TasteOf<span style="color:#F4D8B8;">Mekong</span>
                </a>
                <div class="animate__animated animate__fadeInUp animate__delay-1s" style="position:relative; z-index:1; max-width:440px; padding:28px 0;">
                    <div style="display:inline-flex; align-items:center; gap:8px; padding:8px 15px; margin-bottom:22px; border:1px solid rgba(255,255,255,.25); border-radius:50px; background:rgba(255,255,255,.10); font-size:.82rem; font-weight:600;">
                        <i class="bi bi-heart-fill" style="color:#F4D8B8;"></i> Cùng nhau chia sẻ
                    </div>
                    <h1 style="font-size:clamp(2.1rem,4vw,3.25rem); line-height:1.2; font-weight:800; margin-bottom:18px;">Góp thêm hương vị,<br /><span style="color:#F4D8B8;">lan tỏa yêu thương.</span></h1>
                    <p style="font-size:1rem; line-height:1.9; color:rgba(255,255,255,.82); margin:0;">Tạo tài khoản TasteOfMekong để lưu công thức yêu thích và chia sẻ những món ngon mang đậm bản sắc miền Tây.</p>
                </div>
                <div style="position:relative; z-index:1; display:flex; align-items:center; gap:12px; color:rgba(255,255,255,.72); font-size:.82rem;">
                    <span style="width:34px; height:1px; background:#F4D8B8;"></span> Một tài khoản – ngàn công thức ngon
                </div>
            </section>

            <section class="col-lg-6 d-flex align-items-center justify-content-center animate__animated animate__fadeInRight" style="padding:clamp(28px,5vw,58px);">
                <div style="width:100%; max-width:430px;">
                    <div class="d-lg-none text-center mb-4">
                        <a href="TrangChu.aspx" style="color:#B86B3D; text-decoration:none; font-size:1.35rem; font-weight:800;"><i class="bi bi-compass-fill me-2"></i>TasteOf<span style="color:#687B53;">Mekong</span></a>
                    </div>
                    <div style="margin-bottom:26px;">
                        <div style="display:inline-flex; align-items:center; gap:7px; color:#687B53; background:rgba(104,123,83,.12); padding:7px 13px; border-radius:50px; font-size:.78rem; font-weight:700; margin-bottom:15px;">
                            <i class="bi bi-person-plus-fill"></i> THAM GIA CỘNG ĐỒNG
                        </div>
                        <h2 style="font-size:2rem; font-weight:800; color:#382E26; margin-bottom:8px;">Tạo tài khoản</h2>
                        <p style="color:#6E6259; margin:0; font-size:.9rem;">Điền thông tin bên dưới để bắt đầu hành trình nhé!</p>
                    </div>

                    <div style="margin-bottom:16px;">
                        <label for="txtHoTen" style="display:block; font-size:.86rem; font-weight:700; margin-bottom:8px;">Họ và tên</label>
                        <div style="position:relative;">
                            <i class="bi bi-person" style="position:absolute; left:16px; top:50%; transform:translateY(-50%); color:#A18F7D; font-size:1.05rem;"></i>
                            <input id="txtHoTen" name="hoten" type="text" autocomplete="name" placeholder="Nhập họ và tên của bạn" required
                                style="width:100%; height:50px; padding:0 15px 0 46px; border:1px solid #E9DED1; border-radius:13px; outline:none; background:#FCF9F4; color:#382E26; font:500 .88rem 'Be Vietnam Pro',sans-serif; transition:all .25s ease;"
                                onfocus="this.style.borderColor='#B86B3D';this.style.boxShadow='0 0 0 4px rgba(184,107,61,.10)';this.style.background='#fff';"
                                onblur="this.style.borderColor='#E9DED1';this.style.boxShadow='none';this.style.background='#FCF9F4';" />
                        </div>
                    </div>

                    <div style="margin-bottom:16px;">
                        <label for="txtEmail" style="display:block; font-size:.86rem; font-weight:700; margin-bottom:8px;">Email</label>
                        <div style="position:relative;">
                            <i class="bi bi-envelope" style="position:absolute; left:16px; top:50%; transform:translateY(-50%); color:#A18F7D; font-size:1.05rem;"></i>
                            <input id="txtEmail" name="email" type="email" autocomplete="email" placeholder="example@email.com" required
                                style="width:100%; height:50px; padding:0 15px 0 46px; border:1px solid #E9DED1; border-radius:13px; outline:none; background:#FCF9F4; color:#382E26; font:500 .88rem 'Be Vietnam Pro',sans-serif; transition:all .25s ease;"
                                onfocus="this.style.borderColor='#B86B3D';this.style.boxShadow='0 0 0 4px rgba(184,107,61,.10)';this.style.background='#fff';"
                                onblur="this.style.borderColor='#E9DED1';this.style.boxShadow='none';this.style.background='#FCF9F4';" />
                        </div>
                    </div>

                    <div style="margin-bottom:16px;">
                        <label for="txtMatKhau" style="display:block; font-size:.86rem; font-weight:700; margin-bottom:8px;">Mật khẩu</label>
                        <div style="position:relative;">
                            <i class="bi bi-lock" style="position:absolute; left:16px; top:50%; transform:translateY(-50%); color:#A18F7D; font-size:1.05rem;"></i>
                            <input id="txtMatKhau" name="matkhau" type="password" autocomplete="new-password" placeholder="Tạo mật khẩu" required
                                style="width:100%; height:50px; padding:0 48px 0 46px; border:1px solid #E9DED1; border-radius:13px; outline:none; background:#FCF9F4; color:#382E26; font:500 .88rem 'Be Vietnam Pro',sans-serif; transition:all .25s ease;"
                                onfocus="this.style.borderColor='#B86B3D';this.style.boxShadow='0 0 0 4px rgba(184,107,61,.10)';this.style.background='#fff';"
                                onblur="this.style.borderColor='#E9DED1';this.style.boxShadow='none';this.style.background='#FCF9F4';" />
                            <button type="button" aria-label="Hiện hoặc ẩn mật khẩu" onclick="toggleRegisterMainPassword()" style="position:absolute; right:12px; top:50%; transform:translateY(-50%); border:0; background:transparent; color:#8C7D70; font-size:1.05rem; padding:6px;"><i class="bi bi-eye"></i></button>
                        </div>
                    </div>

                    <div style="margin-bottom:19px;">
                        <label for="txtXacNhanMatKhau" style="display:block; font-size:.86rem; font-weight:700; margin-bottom:8px;">Xác nhận mật khẩu</label>
                        <div style="position:relative;">
                            <i class="bi bi-shield-lock" style="position:absolute; left:16px; top:50%; transform:translateY(-50%); color:#A18F7D; font-size:1.05rem;"></i>
                            <input id="txtXacNhanMatKhau" name="xacnhanmatkhau" type="password" autocomplete="new-password" placeholder="Nhập lại mật khẩu" required
                                style="width:100%; height:50px; padding:0 48px 0 46px; border:1px solid #E9DED1; border-radius:13px; outline:none; background:#FCF9F4; color:#382E26; font:500 .88rem 'Be Vietnam Pro',sans-serif; transition:all .25s ease;"
                                onfocus="this.style.borderColor='#B86B3D';this.style.boxShadow='0 0 0 4px rgba(184,107,61,.10)';this.style.background='#fff';"
                                onblur="this.style.borderColor='#E9DED1';this.style.boxShadow='none';this.style.background='#FCF9F4';" />
                            <button type="button" aria-label="Hiện hoặc ẩn xác nhận mật khẩu" onclick="toggleRegisterConfirmPassword()" style="position:absolute; right:12px; top:50%; transform:translateY(-50%); border:0; background:transparent; color:#8C7D70; font-size:1.05rem; padding:6px;"><i class="bi bi-eye"></i></button>
                        </div>
                        <small id="passwordHint" style="display:none; margin-top:7px; color:#B86B3D; font-size:.78rem;">Mật khẩu xác nhận chưa khớp.</small>
                    </div>

                    <button type="button" onclick="validateRegisterDemo()" style="width:100%; height:52px; border:0; border-radius:14px; color:#fff; background:linear-gradient(100deg,#B86B3D,#C77C4D); font:700 .94rem 'Be Vietnam Pro',sans-serif; box-shadow:0 10px 22px rgba(184,107,61,.23); transition:all .25s ease; cursor:pointer;"
                        onmouseover="this.style.transform='translateY(-3px)';this.style.boxShadow='0 15px 28px rgba(184,107,61,.30)';"
                        onmouseout="this.style.transform='translateY(0)';this.style.boxShadow='0 10px 22px rgba(184,107,61,.23)';">
                        Tạo tài khoản <i class="bi bi-arrow-right ms-2"></i>
                    </button>
                    <div id="demoMessage" role="status" style="display:none; margin-top:12px; padding:10px 12px; border-radius:12px; background:#F8F1E7; color:#687B53; font-size:.8rem; text-align:center;">Thông tin hợp lệ trên giao diện. Chức năng tạo tài khoản sẽ được kết nối sau.</div>

                    <p style="text-align:center; color:#6E6259; font-size:.86rem; margin:23px 0 0;">Bạn đã có tài khoản?
                        <a href="DangNhap.aspx" style="color:#B86B3D; font-weight:700; text-decoration:none;">Đăng nhập</a>
                    </p>
                    <p style="text-align:center; margin:18px 0 0;"><a href="TrangChu.aspx" style="color:#8B7B6C; font-size:.8rem; text-decoration:none;"><i class="bi bi-arrow-left me-1"></i> Quay về trang chủ</a></p>
                </div>
            </section>
        </div>
    </main>
</form>
<script>
/* Hiện hoặc ẩn ô mật khẩu */
function toggleRegisterMainPassword() {
    var input = document.getElementById('txtMatKhau');
    if (!(input instanceof HTMLInputElement)) {
        return;
    }

    var button = input.parentElement
        ? input.parentElement.querySelector('button')
        : null;

    input.type = input.type === 'password' ? 'text' : 'password';

    if (button) {
        var icon = button.querySelector('i');
        if (icon) {
            icon.className = input.type === 'password'
                ? 'bi bi-eye'
                : 'bi bi-eye-slash';
        }
    }
}

/* Hiện hoặc ẩn ô xác nhận mật khẩu */
function toggleRegisterConfirmPassword() {
    var input = document.getElementById('txtXacNhanMatKhau');
    if (!(input instanceof HTMLInputElement)) {
        return;
    }

    var button = input.parentElement
        ? input.parentElement.querySelector('button')
        : null;

    input.type = input.type === 'password' ? 'text' : 'password';

    if (button) {
        var icon = button.querySelector('i');
        if (icon) {
            icon.className = input.type === 'password'
                ? 'bi bi-eye'
                : 'bi bi-eye-slash';
        }
    }
}

/* Kiểm tra mật khẩu xác nhận trên giao diện minh họa */
function validateRegisterDemo() {
    var passwordInput = document.getElementById('txtMatKhau');
    var confirmInput = document.getElementById('txtXacNhanMatKhau');
    var hint = document.getElementById('passwordHint');
    var message = document.getElementById('demoMessage');

    if (!(passwordInput instanceof HTMLInputElement) ||
        !(confirmInput instanceof HTMLInputElement) ||
        !(hint instanceof HTMLElement) ||
        !(message instanceof HTMLElement)) {
        return;
    }

    if (passwordInput.value !== confirmInput.value) {
        hint.style.display = 'block';
        message.style.display = 'none';
        confirmInput.focus();
        return;
    }

    hint.style.display = 'none';
    message.style.display = 'block';
    message.className = 'animate__animated animate__fadeIn';
}
</script>
</body>
</html>
