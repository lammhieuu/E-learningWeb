using Elearning.Models;
using Elearning.Providers;
using Elearning.Results;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.OAuth;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using System.Web.Http.ModelBinding;

namespace Elearning.Controllers
{
    [Authorize]
    [RoutePrefix("api/Account")]
    public class AccountController : ApiController
    {
        private const string LocalLoginProvider = "Local";
        private ApplicationUserManager _userManager;
        private readonly ApplicationDbContext _context = new ApplicationDbContext();

        private ApplicationRoleManager _roleManager;
        public ApplicationRoleManager RoleManager
            => _roleManager ?? Request.GetOwinContext().GetUserManager<ApplicationRoleManager>();

        public AccountController()
        {
        }

        public AccountController(ApplicationUserManager userManager,
            ISecureDataFormat<AuthenticationTicket> accessTokenFormat)
        {
            UserManager = userManager;
            AccessTokenFormat = accessTokenFormat;
        }

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? Request.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        public ISecureDataFormat<AuthenticationTicket> AccessTokenFormat { get; private set; }

        // GET api/Account/UserInfo
        [HostAuthentication(DefaultAuthenticationTypes.ExternalBearer)]
        [Route("UserInfo")]
        public UserInfoViewModel GetUserInfo()
        {
            ExternalLoginData externalLogin = ExternalLoginData.FromIdentity(User.Identity as ClaimsIdentity);

            return new UserInfoViewModel
            {
                Email = User.Identity.GetUserName(),
                HasRegistered = externalLogin == null,
                LoginProvider = externalLogin != null ? externalLogin.LoginProvider : null
            };
        }

        // POST api/Account/Logout
        [Route("Logout")]
        public IHttpActionResult Logout()
        {
            Authentication.SignOut(CookieAuthenticationDefaults.AuthenticationType);
            return Ok();
        }

        // GET api/Account/ManageInfo?returnUrl=%2F&generateState=true
        [Route("ManageInfo")]
        public async Task<ManageInfoViewModel> GetManageInfo(string returnUrl, bool generateState = false)
        {
            IdentityUser user = await UserManager.FindByIdAsync(User.Identity.GetUserId());

            if (user == null)
            {
                return null;
            }

            List<UserLoginInfoViewModel> logins = new List<UserLoginInfoViewModel>();

            foreach (IdentityUserLogin linkedAccount in user.Logins)
            {
                logins.Add(new UserLoginInfoViewModel
                {
                    LoginProvider = linkedAccount.LoginProvider,
                    ProviderKey = linkedAccount.ProviderKey
                });
            }

            if (user.PasswordHash != null)
            {
                logins.Add(new UserLoginInfoViewModel
                {
                    LoginProvider = LocalLoginProvider,
                    ProviderKey = user.UserName,
                });
            }

            return new ManageInfoViewModel
            {
                LocalLoginProvider = LocalLoginProvider,
                Email = user.UserName,
                Logins = logins,
                ExternalLoginProviders = GetExternalLogins(returnUrl, generateState)
            };
        }

        // POST api/Account/ChangePassword
        [Route("ChangePassword")]
        public async Task<IHttpActionResult> ChangePassword(ChangePasswordBindingModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            IdentityResult result = await UserManager.ChangePasswordAsync(User.Identity.GetUserId(), model.OldPassword,
                model.NewPassword);
            
            if (!result.Succeeded)
            {
                return GetErrorResult(result);
            }

            return Ok();
        }

        // POST api/Account/SetPassword
        [Route("SetPassword")]
        public async Task<IHttpActionResult> SetPassword(SetPasswordBindingModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            IdentityResult result = await UserManager.AddPasswordAsync(User.Identity.GetUserId(), model.NewPassword);

            if (!result.Succeeded)
            {
                return GetErrorResult(result);
            }

            return Ok();
        }

        // POST api/Account/AddExternalLogin
        [Route("AddExternalLogin")]
        public async Task<IHttpActionResult> AddExternalLogin(AddExternalLoginBindingModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            Authentication.SignOut(DefaultAuthenticationTypes.ExternalCookie);

            AuthenticationTicket ticket = AccessTokenFormat.Unprotect(model.ExternalAccessToken);

            if (ticket == null || ticket.Identity == null || (ticket.Properties != null
                && ticket.Properties.ExpiresUtc.HasValue
                && ticket.Properties.ExpiresUtc.Value < DateTimeOffset.UtcNow))
            {
                return BadRequest("External login failure.");
            }

            ExternalLoginData externalData = ExternalLoginData.FromIdentity(ticket.Identity);

            if (externalData == null)
            {
                return BadRequest("The external login is already associated with an account.");
            }

            IdentityResult result = await UserManager.AddLoginAsync(User.Identity.GetUserId(),
                new UserLoginInfo(externalData.LoginProvider, externalData.ProviderKey));

            if (!result.Succeeded)
            {
                return GetErrorResult(result);
            }

            return Ok();
        }

        // POST api/Account/RemoveLogin
        [Route("RemoveLogin")]
        public async Task<IHttpActionResult> RemoveLogin(RemoveLoginBindingModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            IdentityResult result;

            if (model.LoginProvider == LocalLoginProvider)
            {
                result = await UserManager.RemovePasswordAsync(User.Identity.GetUserId());
            }
            else
            {
                result = await UserManager.RemoveLoginAsync(User.Identity.GetUserId(),
                    new UserLoginInfo(model.LoginProvider, model.ProviderKey));
            }

            if (!result.Succeeded)
            {
                return GetErrorResult(result);
            }

            return Ok();
        }

        // GET api/Account/ExternalLogin
        [OverrideAuthentication]
        [HostAuthentication(DefaultAuthenticationTypes.ExternalCookie)]
        [AllowAnonymous]
        [Route("ExternalLogin", Name = "ExternalLogin")]
        public async Task<IHttpActionResult> GetExternalLogin(string provider, string error = null)
        {
            if (error != null)
            {
                return Redirect(Url.Content("~/") + "#error=" + Uri.EscapeDataString(error));
            }

            if (!User.Identity.IsAuthenticated)
            {
                return new ChallengeResult(provider, this);
            }

            ExternalLoginData externalLogin = ExternalLoginData.FromIdentity(User.Identity as ClaimsIdentity);

            if (externalLogin == null)
            {
                return InternalServerError();
            }

            if (externalLogin.LoginProvider != provider)
            {
                Authentication.SignOut(DefaultAuthenticationTypes.ExternalCookie);
                return new ChallengeResult(provider, this);
            }

            ApplicationUser user = await UserManager.FindAsync(new UserLoginInfo(externalLogin.LoginProvider,
                externalLogin.ProviderKey));

            bool hasRegistered = user != null;

            if (hasRegistered)
            {
                Authentication.SignOut(DefaultAuthenticationTypes.ExternalCookie);
                
                 ClaimsIdentity oAuthIdentity = await user.GenerateUserIdentityAsync(UserManager,
                    OAuthDefaults.AuthenticationType);
                ClaimsIdentity cookieIdentity = await user.GenerateUserIdentityAsync(UserManager,
                    CookieAuthenticationDefaults.AuthenticationType);

                AuthenticationProperties properties = ApplicationOAuthProvider.CreateProperties(user.UserName);
                Authentication.SignIn(properties, oAuthIdentity, cookieIdentity);
            }
            else
            {
                IEnumerable<Claim> claims = externalLogin.GetClaims();
                ClaimsIdentity identity = new ClaimsIdentity(claims, OAuthDefaults.AuthenticationType);
                Authentication.SignIn(identity);
            }

            return Ok();
        }

        // GET api/Account/ExternalLogins?returnUrl=%2F&generateState=true
        [AllowAnonymous]
        [Route("ExternalLogins")]
        public IEnumerable<ExternalLoginViewModel> GetExternalLogins(string returnUrl, bool generateState = false)
        {
            IEnumerable<AuthenticationDescription> descriptions = Authentication.GetExternalAuthenticationTypes();
            List<ExternalLoginViewModel> logins = new List<ExternalLoginViewModel>();

            string state;

            if (generateState)
            {
                const int strengthInBits = 256;
                state = RandomOAuthStateGenerator.Generate(strengthInBits);
            }
            else
            {
                state = null;
            }

            foreach (AuthenticationDescription description in descriptions)
            {
                ExternalLoginViewModel login = new ExternalLoginViewModel
                {
                    Name = description.Caption,
                    Url = Url.Route("ExternalLogin", new
                    {
                        provider = description.AuthenticationType,
                        response_type = "token",
                        client_id = Startup.PublicClientId,
                        redirect_uri = new Uri(Request.RequestUri, returnUrl).AbsoluteUri,
                        state = state
                    }),
                    State = state
                };
                logins.Add(login);
            }

            return logins;
        }

        //[AllowAnonymous]
        //[HttpPost, Route("Register")]
        //public async Task<IHttpActionResult> Register(RegisterBindingModel model)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    // 1. Check username/email
        //    if (await UserManager.FindByNameAsync(model.UserName) != null)
        //        return BadRequest($"Username '{model.UserName}' đã được sử dụng.");
        //    if (await UserManager.FindByEmailAsync(model.Email) != null)
        //        return BadRequest($"Email '{model.Email}' đã được đăng ký.");
        //    if (await UserManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == model.PhoneNumber) != null)
        //        return BadRequest($"Số điện thoại '{model.PhoneNumber}' đã được đăng ký.");

        //    // 2. Check tỉnh, phường
        //    if (!await _context.dM_Tinh_Thanhphos.AnyAsync(t => t.Id_tinh_thanh_Pho == model.Id_thanhpho && !t.IsDelete))
        //        return BadRequest($"Tỉnh/thành phố với Id {model.Id_thanhpho} không tồn tại.");
        //    if (!await _context.dM_Phuong_Xas.AnyAsync(p =>
        //          p.Id_phuong_xa == model.Id_phuong_xa
        //       && p.Id_tinh_thanh_Pho == model.Id_thanhpho
        //       && !p.IsDelete))
        //        return BadRequest($"Phường/xã với Id {model.Id_phuong_xa} không hợp lệ cho tỉnh {model.Id_thanhpho}.");

        //    // 3. Tạo user
        //    var user = new ApplicationUser
        //    {
        //        UserName = model.UserName,
        //        Email = model.Email,
        //        PhoneNumber = model.PhoneNumber,
        //        Id_thanhpho = model.Id_thanhpho,
        //        Id_phuong_xa = model.Id_phuong_xa,
        //        DisplayName = model.DisplayName, 
        //        Status = true
        //    };

        //    using (var tx = _context.Database.BeginTransaction())
        //    {
        //        var createResult = await UserManager.CreateAsync(user, model.Password);
        //        if (!createResult.Succeeded)
        //            return GetErrorResult(createResult);

        //        const string defaultRole = "học viên";
        //        var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == defaultRole);
        //        if (role == null)
        //        {
        //            await UserManager.DeleteAsync(user);
        //            return BadRequest($"Role mặc định '{defaultRole}' không tồn tại.");
        //        }

        //        var addRoleResult = await UserManager.AddToRoleAsync(user.Id, defaultRole);
        //        if (!addRoleResult.Succeeded)
        //        {
        //            await UserManager.DeleteAsync(user);
        //            return GetErrorResult(addRoleResult);
        //        }

        //        tx.Commit();
        //    }


        //    return Ok("Đăng ký thành công với role 'học viên'!");
        //}

        [AllowAnonymous]
        [HttpPost, Route("Register")]
        public async Task<IHttpActionResult> Register(RegisterBindingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Nếu không truyền thì gán mặc định 0
            if (model.Id_thanhpho == null) model.Id_thanhpho = 0;
            if (model.Id_phuong_xa == null) model.Id_phuong_xa = 0;

            // 1. Check username/email
            if (await UserManager.FindByNameAsync(model.UserName) != null)
                return BadRequest($"Username '{model.UserName}' đã được sử dụng.");
            if (await UserManager.FindByEmailAsync(model.Email) != null)
                return BadRequest($"Email '{model.Email}' đã được đăng ký.");

            // 2. Check phone
            if (!string.IsNullOrWhiteSpace(model.PhoneNumber))
            {
                if (await UserManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == model.PhoneNumber) != null)
                    return BadRequest($"Số điện thoại '{model.PhoneNumber}' đã được đăng ký.");
            }

            // 3. Check tỉnh/thành phố nếu > 0
            if (model.Id_thanhpho > 0)
            {
                if (!await _context.dM_Tinh_Thanhphos.AnyAsync(t => t.Id_tinh_thanh_Pho == model.Id_thanhpho && !t.IsDelete))
                    return BadRequest($"Tỉnh/thành phố với Id {model.Id_thanhpho} không tồn tại.");

                // Nếu có phường/xã
                if (model.Id_phuong_xa > 0)
                {
                    if (!await _context.dM_Phuong_Xas.AnyAsync(p =>
                          p.Id_phuong_xa == model.Id_phuong_xa
                       && p.Id_tinh_thanh_Pho == model.Id_thanhpho
                       && !p.IsDelete))
                        return BadRequest($"Phường/xã với Id {model.Id_phuong_xa} không hợp lệ cho tỉnh {model.Id_thanhpho}.");
                }
            }

            // 4. Tạo user
            var user = new ApplicationUser
            {
                UserName = model.UserName,
                Email = model.Email,
                PhoneNumber = string.IsNullOrWhiteSpace(model.PhoneNumber) ? null : model.PhoneNumber,
                Id_thanhpho = model.Id_thanhpho,   
                Id_phuong_xa = model.Id_phuong_xa, 
                DisplayName = model.DisplayName,
                Status = true
            };

            using (var tx = _context.Database.BeginTransaction())
            {
                var createResult = await UserManager.CreateAsync(user, model.Password);
                if (!createResult.Succeeded)
                    return GetErrorResult(createResult);

                const string defaultRole = "học viên";
                var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == defaultRole);
                if (role == null)
                {
                    await UserManager.DeleteAsync(user);
                    return BadRequest($"Role mặc định '{defaultRole}' không tồn tại.");
                }

                var addRoleResult = await UserManager.AddToRoleAsync(user.Id, defaultRole);
                if (!addRoleResult.Succeeded)
                {
                    await UserManager.DeleteAsync(user);
                    return GetErrorResult(addRoleResult);
                }

                tx.Commit();
            }

            return Ok("Đăng ký thành công với role 'học viên'!");
        }








        //reset mật khẩu
        [Authorize(Roles = "admin")]
        [HttpPost, Route("ResetPassword")]
        public async Task<IHttpActionResult> ResetPasswordToDefault([FromUri] string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return BadRequest("Phải truyền vào userId.");

            // 1. Tìm user theo Id
            var user = await UserManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound();

            // 2. Tạo token reset
            var token = await UserManager.GeneratePasswordResetTokenAsync(user.Id);

            // 3. Reset về mật khẩu mặc định
            const string defaultPassword = "Ab123456!";
            var result = await UserManager.ResetPasswordAsync(user.Id, token, defaultPassword);
            if (!result.Succeeded)
            {
                // Gom lỗi và trả về BadRequest
                foreach (var err in result.Errors)
                    ModelState.AddModelError("", err);
                return BadRequest(ModelState);
            }

            return Ok(new
            {
                success = true,
                message = $@"Đã reset mật khẩu của user {user.UserName} về ""{defaultPassword}""."
            });

        }






        // POST api/Account/RegisterExternal
        [OverrideAuthentication]
        [HostAuthentication(DefaultAuthenticationTypes.ExternalBearer)]
        [Route("RegisterExternal")]
        public async Task<IHttpActionResult> RegisterExternal(RegisterExternalBindingModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var info = await Authentication.GetExternalLoginInfoAsync();
            if (info == null)
            {
                return InternalServerError();
            }

            var user = new ApplicationUser() { UserName = model.Email, Email = model.Email };

            IdentityResult result = await UserManager.CreateAsync(user);
            if (!result.Succeeded)
            {
                return GetErrorResult(result);
            }

            result = await UserManager.AddLoginAsync(user.Id, info.Login);
            if (!result.Succeeded)
            {
                return GetErrorResult(result); 
            }
            return Ok();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _userManager != null)
            {
                _userManager.Dispose();
                _userManager = null;
            }

            base.Dispose(disposing);
        }


        

        [Authorize(Roles = "admin, giáo viên")]
        [HttpPost, Route("import_taikhoan")]
        public async Task<IHttpActionResult> ImportUsers()
        {
            if (!Request.Content.IsMimeMultipartContent())
                return Content(HttpStatusCode.UnsupportedMediaType, "Không hỗ trợ định dạng");

            var provider = new MultipartMemoryStreamProvider();
            await Request.Content.ReadAsMultipartAsync(provider);
            var file = provider.Contents
                               .FirstOrDefault(c => c.Headers.ContentDisposition?.FileName != null);
            if (file == null)
                return BadRequest("Chưa upload file");

            var filename = file.Headers.ContentDisposition.FileName.Trim('"');
            var ext = Path.GetExtension(filename).ToLowerInvariant();
            if (ext != ".xlsx" && ext != ".xls")
                return BadRequest("Chỉ hỗ trợ Excel (.xlsx, .xls)");

            using (var stream = await file.ReadAsStreamAsync())
            using (var pkg = new ExcelPackage(stream))
            {
                var ws = pkg.Workbook.Worksheets.FirstOrDefault();
                if (ws == null)
                    return BadRequest("File không có worksheet");

                int rowCount = ws.Dimension.Rows;
                int colCount = ws.Dimension.Columns;

                // key: dòng nguồn, value: danh sách cột lỗi trên dòng đó
                var errorColumns = new Dictionary<int, List<int>>();

                for (int row = 2; row <= rowCount; row++)
                {
                    var rowErrCols = new List<int>();

                    var email = ws.Cells[row, 2].GetValue<string>()?.Trim();
                    var plainPassword = ws.Cells[row, 3].GetValue<string>()?.Trim();
                    var phoneNumber = ws.Cells[row, 4].GetValue<string>()?.Trim();
                    var userName = ws.Cells[row, 5].GetValue<string>()?.Trim();
                    var roleName = ws.Cells[row, 6].GetValue<string>()?.Trim();

                    // Validate cơ bản
                    if (string.IsNullOrEmpty(email)) rowErrCols.Add(2);
                    if (string.IsNullOrEmpty(plainPassword)) rowErrCols.Add(3);
                    if (string.IsNullOrEmpty(userName)) rowErrCols.Add(5);

                    // Kiểm tra tồn tại
                    if (!string.IsNullOrEmpty(email) && await UserManager.FindByEmailAsync(email) != null)
                        rowErrCols.Add(2);
                    if (!string.IsNullOrEmpty(userName) && await UserManager.FindByNameAsync(userName) != null)
                        rowErrCols.Add(5);

                    if (rowErrCols.Any())
                    {
                        errorColumns[row] = rowErrCols;
                        continue;
                    }

                    // Tạo user và gán role (giữ nguyên logic cũ)...
                    var user = new ApplicationUser
                    {
                        Email = email,
                        PhoneNumber = phoneNumber,
                        PhoneNumberConfirmed = !string.IsNullOrEmpty(phoneNumber),
                        UserName = userName,
                        Status = true
                    };

                    var createRes = await UserManager.CreateAsync(user, plainPassword);
                    if (!createRes.Succeeded)
                    {
                        // nếu tạo không thành công, đánh dấu ô Password
                        errorColumns[row] = new List<int> { 3 };
                        continue;
                    }

                    var roleRes = await UserManager.AddToRoleAsync(user.Id, roleName);
                    if (!roleRes.Succeeded)
                    {
                        // nếu gán role không thành công, đánh dấu ô Role
                        errorColumns[row] = new List<int> { 6 };
                        continue;
                    }
                }

                // Nếu có lỗi, build file trả về với tô màu từng ô lỗi
                if (errorColumns.Any())
                {
                    using (var errorPkg = new ExcelPackage())
                    {
                        var errorWs = errorPkg.Workbook.Worksheets.Add("Errors");

                        // Copy header
                        for (int c = 1; c <= colCount; c++)
                            errorWs.Cells[1, c].Value = ws.Cells[1, c].Value;

                        int outRow = 2;
                        foreach (var kv in errorColumns)
                        {
                            int srcRow = kv.Key;
                            var cols = kv.Value;

                            // Copy toàn bộ giá trị
                            for (int c = 1; c <= colCount; c++)
                            {
                                errorWs.Cells[outRow, c].Value = ws.Cells[srcRow, c].Value;
                            }

                            // Chỉ tô màu các ô lỗi
                            foreach (var c in cols)
                            {
                                var cell = errorWs.Cells[outRow, c];
                                cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Yellow);
                            }

                            outRow++;
                        }

                        var outputBytes = errorPkg.GetAsByteArray();
                        var resp = Request.CreateResponse(HttpStatusCode.OK);
                        resp.Content = new ByteArrayContent(outputBytes);
                        resp.Content.Headers.ContentType = new MediaTypeHeaderValue(
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                        resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                        {
                            FileName = Path.GetFileNameWithoutExtension(filename) + "_errors" + Path.GetExtension(filename)
                        };
                        return ResponseMessage(resp);
                    }
                }
            }

            return Ok(new { message = "Import thành công" });
        }



        // download file mẫu
        [Authorize(Roles = "admin, giáo viên")]
        [HttpGet]
        [Route("download_template_user")]
        public HttpResponseMessage DownloadTemplate()
        {
            var templatePath = System.Web.Hosting.HostingEnvironment.MapPath("~/Templates/user_teamplate.xlsx");
            if (!File.Exists(templatePath))
                return Request.CreateResponse(HttpStatusCode.NotFound);

            var bytes = File.ReadAllBytes(templatePath);
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new ByteArrayContent(bytes)
            };
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = "import_nganhangcauhoi.xlsx"
            };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            return response;
        }






        // danh sách người dùng
        [Authorize(Roles = "admin")]
        [HttpGet, Route("GetUsers")]
        public async Task<IHttpActionResult> GetUsers()
        {
            // 1. Load tất cả user, user-role, role list
            var users = await UserManager.Users.ToListAsync();
            var userRoles = await _context.Set<IdentityUserRole>().ToListAsync();
            var rolesList = await RoleManager.Roles.ToListAsync();

            // 2. Load danh mục tỉnh và phường/xã
            var provinces = await _context.dM_Tinh_Thanhphos
                                          .Where(t => !t.IsDelete)
                                          .ToListAsync();
            var wards = await _context.dM_Phuong_Xas
                                          .Where(p => !p.IsDelete)
                                          .ToListAsync();

            // 3. Project ra DTO
            var data = users.Select(u => new
            {
                u.Id,
                u.UserName,
                u.Email,
                u.PhoneNumber,
                u.DisplayName,

                // Lấy tên tỉnh và phường/xã theo Id
                Province = provinces
                    .FirstOrDefault(t => t.Id_tinh_thanh_Pho == u.Id_thanhpho)
                    ?.Ten_tinh_thanh_pho,

                Ward = wards
                    .FirstOrDefault(p => p.Id_phuong_xa == u.Id_phuong_xa)
                    ?.Ten_phuong_xa,

                // Danh sách roles
                Roles = userRoles
                    .Where(ur => ur.UserId == u.Id)
                    .Select(ur =>
                    {
                        var role = rolesList.FirstOrDefault(r => r.Id == ur.RoleId);
                        return new
                        {
                            RoleName = role?.Name
                        };
                    })
                    .ToList()
            });

            return Ok(new
            {
                success = true,
                data = data
            });
        }

        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpGet, Route("GetUserDetail")]
        [ResponseType(typeof(object))]
        public async Task<IHttpActionResult> GetUserById([FromUri] Guid id)
        {
            // 1. Lấy user
            var user = await UserManager.FindByIdAsync(id.ToString());
            if (user == null)
                return NotFound();

     
            var userRoles = await _context.Set<IdentityUserRole>().ToListAsync();
            var rolesList = await RoleManager.Roles.ToListAsync();
            var provinces = await _context.dM_Tinh_Thanhphos.Where(t => !t.IsDelete).ToListAsync();
            var wards = await _context.dM_Phuong_Xas.Where(p => !p.IsDelete).ToListAsync();

            // 3. Gán thông tin
            var result = new
            {
                user.Id,
                user.UserName,
                user.Email,
                user.PhoneNumber,
                user.DisplayName,

                Province = provinces
                        .Where(t => t.Id_tinh_thanh_Pho == user.Id_thanhpho)
                        .Select(t => new
                        {
                            Id_tinh = t.Id_tinh_thanh_Pho,
                            Name = t.Ten_tinh_thanh_pho
                        })
                        .FirstOrDefault(),

                Ward = wards
                    .Where(p => p.Id_phuong_xa == user.Id_phuong_xa)
                    .Select(p => new
                    {
                        Id_phuong = p.Id_phuong_xa,
                        Name = p.Ten_phuong_xa
                    })
                    .FirstOrDefault(),


                Roles = userRoles
                    .Where(ur => ur.UserId == user.Id)
                    .Select(ur =>
                    {
                        var role = rolesList.FirstOrDefault(r => r.Id == ur.RoleId);
                        return new
                        {
                            role.Id,
                            role.Name
                        };
                    })
                    .ToList()
            };

            return Ok(new
            {
                success = true,
                data = result
            });
        }




        // class sửa thông tin ngươi dùng
        public class EditUserModel
        {
            public string Email { get; set; }
            public string PhoneNumber { get; set; }

            public int Id_thanhpho { get; set; }
            public int Id_phuong_xa { get; set; }
            public string DisplayName { get; set; } // tên hiển thị của người dùng
            public string Role { get; set; }
        }
		// sửa thông tin người dùng
		//[Authorize(Roles = "admin, giáo viên, học viên")]
		//[HttpPut, Route("Suathongtinnguoidung")]
		//public async Task<IHttpActionResult> EditUser(
		//       [FromUri] string id_user,
		//      [FromBody] EditUserModel model
		//  )
		//{
		//    if (!ModelState.IsValid)
		//        return BadRequest(ModelState);

		//    // 1. Tìm user
		//    var user = await UserManager.FindByIdAsync(id_user);
		//    if (user == null)
		//        return NotFound();

		//    // 2. Validate tỉnh/phường
		//    if (!await _context.dM_Tinh_Thanhphos
		//         .AnyAsync(t => t.Id_tinh_thanh_Pho == model.Id_thanhpho && !t.IsDelete))
		//    {
		//        return BadRequest($"Tỉnh/thành phố với Id {model.Id_thanhpho} không tồn tại.");
		//    }
		//    if (!await _context.dM_Phuong_Xas.AnyAsync(p =>
		//          p.Id_phuong_xa == model.Id_phuong_xa
		//       && p.Id_tinh_thanh_Pho == model.Id_thanhpho
		//       && !p.IsDelete))
		//    {
		//        return BadRequest($"Phường/xã với Id {model.Id_phuong_xa} không hợp lệ cho tỉnh {model.Id_thanhpho}.");
		//    }
		//    if (!string.IsNullOrEmpty(model.Email))
		//    {
		//        var existedEmail = await UserManager.FindByEmailAsync(model.Email);
		//        if (existedEmail != null && existedEmail.Id != user.Id)
		//        {
		//            return BadRequest($"Email '{model.Email}' đã được sử dụng bởi tài khoản khác.");
		//        }
		//    }


		//    if (!string.IsNullOrEmpty(model.PhoneNumber))
		//    {
		//        var existedPhone = await _context.Users
		//            .Where(u => u.PhoneNumber == model.PhoneNumber && u.Id != user.Id)
		//            .FirstOrDefaultAsync();

		//        if (existedPhone != null)
		//        {
		//            return BadRequest($"Số điện thoại '{model.PhoneNumber}' đã được sử dụng bởi tài khoản khác.");
		//        }
		//    }


		//    // 3. Cập nhật thông tin cơ bản và location
		//    user.Email = model.Email;
		//    user.PhoneNumber = model.PhoneNumber;
		//    user.DisplayName = model.DisplayName;
		//    user.Id_thanhpho = model.Id_thanhpho;
		//    user.Id_phuong_xa = model.Id_phuong_xa;

		//    var updateInfo = await UserManager.UpdateAsync(user);
		//    if (!updateInfo.Succeeded)
		//        return GetErrorResult(updateInfo);

		//    // 4. Thay role — chỉ admin mới được phép sửa role
		//    if (User.IsInRole("admin"))
		//    {
		//        var currentRoles = await UserManager.GetRolesAsync(user.Id);
		//        if (currentRoles.Any())
		//        {
		//            var removeRes = await UserManager.RemoveFromRolesAsync(user.Id, currentRoles.ToArray());
		//            if (!removeRes.Succeeded)
		//                return GetErrorResult(removeRes);
		//        }

		//        if (!string.IsNullOrWhiteSpace(model.Role))
		//        {
		//            var addRes = await UserManager.AddToRoleAsync(user.Id, model.Role);
		//            if (!addRes.Succeeded)
		//                return GetErrorResult(addRes);
		//        }
		//    }
		//    // 5. Lấy lại tên tỉnh/phường để trả về
		//    var province = await _context.dM_Tinh_Thanhphos
		//                         .Where(t => t.Id_tinh_thanh_Pho == user.Id_thanhpho)
		//                         .Select(t => t.Ten_tinh_thanh_pho)
		//                         .FirstOrDefaultAsync();
		//    var ward = await _context.dM_Phuong_Xas
		//                         .Where(p => p.Id_phuong_xa == user.Id_phuong_xa)
		//                         .Select(p => p.Ten_phuong_xa)
		//                         .FirstOrDefaultAsync();

		//    return Ok(new
		//    {
		//        success = true,
		//        message = "Cập nhật thành công.",
		//        data = new
		//        {
		//            user.Id,
		//            user.UserName,
		//            user.Email,
		//            user.PhoneNumber,
		//            user.DisplayName,
		//            ProvinceId = user.Id_thanhpho,
		//            ProvinceName = province,
		//            WardId = user.Id_phuong_xa,
		//            WardName = ward,
		//            Role = model.Role
		//        }
		//    });
		//}



		// Lấy thông tin của chính user đang đăng nhập
		[Authorize(Roles = "admin, giáo viên, học viên")]
		[HttpGet, Route("GetMyProfile")]
		[ResponseType(typeof(object))]
		public async Task<IHttpActionResult> GetMyProfile()
		{
			var identity = User.Identity as ClaimsIdentity;
			var userId = identity?.FindFirst("userId")?.Value;

			if (string.IsNullOrEmpty(userId))
				return Unauthorized();

			var user = await UserManager.FindByIdAsync(userId);
			if (user == null)
				return NotFound();

			var userRoles = await _context.Set<IdentityUserRole>().ToListAsync();
			var rolesList = await RoleManager.Roles.ToListAsync();
			var provinces = await _context.dM_Tinh_Thanhphos.Where(t => !t.IsDelete).ToListAsync();
			var wards = await _context.dM_Phuong_Xas.Where(p => !p.IsDelete).ToListAsync();

			var result = new
			{
				user.Id,
				user.UserName,
				user.Email,
				user.PhoneNumber,
				user.DisplayName,
				Province = provinces
						.Where(t => t.Id_tinh_thanh_Pho == user.Id_thanhpho)
						.Select(t => new
						{
							Id_tinh = t.Id_tinh_thanh_Pho,
							Name = t.Ten_tinh_thanh_pho
						})
						.FirstOrDefault(),
				Ward = wards
					.Where(p => p.Id_phuong_xa == user.Id_phuong_xa)
					.Select(p => new
					{
						Id_phuong = p.Id_phuong_xa,
						Name = p.Ten_phuong_xa
					})
					.FirstOrDefault(),
				Roles = userRoles
					.Where(ur => ur.UserId == user.Id)
					.Select(ur =>
					{
						var role = rolesList.FirstOrDefault(r => r.Id == ur.RoleId);
						return new
						{
							role.Id,
							role.Name
						};
					})
					.ToList()
			};

			return Ok(new { success = true, data = result });
		}



		[Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpPut, Route("Suathongtinnguoidung")]
        public async Task<IHttpActionResult> EditUser(
   [FromUri] string id_user,
   [FromBody] EditUserModel model
)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Nếu không truyền thì gán mặc định 0
            if (model.Id_thanhpho == null) model.Id_thanhpho = 0;
            if (model.Id_phuong_xa == null ) model.Id_phuong_xa = 0;

            // 1. Tìm user
            var user = await UserManager.FindByIdAsync(id_user);
            if (user == null)
                return NotFound();

            // 2. Validate tỉnh/thành phố và phường/xã nếu có nhập
            if (model.Id_thanhpho > 0)
            {
                var validProvince = await _context.dM_Tinh_Thanhphos
                    .AnyAsync(t => t.Id_tinh_thanh_Pho == model.Id_thanhpho && !t.IsDelete);
                if (!validProvince)
                    return BadRequest($"Tỉnh/thành phố với Id {model.Id_thanhpho} không tồn tại.");

                if (model.Id_phuong_xa > 0)
                {
                    var validWard = await _context.dM_Phuong_Xas
                        .AnyAsync(p => p.Id_phuong_xa == model.Id_phuong_xa
                                    && p.Id_tinh_thanh_Pho == model.Id_thanhpho
                                    && !p.IsDelete);
                    if (!validWard)
                        return BadRequest($"Phường/xã với Id {model.Id_phuong_xa} không hợp lệ cho tỉnh {model.Id_thanhpho}.");
                }
            }

            // 3. Validate email nếu có nhập
            if (!string.IsNullOrEmpty(model.Email))
            {
                var existedEmail = await UserManager.FindByEmailAsync(model.Email);
                if (existedEmail != null && existedEmail.Id != user.Id)
                    return BadRequest($"Email '{model.Email}' đã được sử dụng bởi tài khoản khác.");
                user.Email = model.Email;
            }

            // 4. Validate phone nếu có nhập
            if (!string.IsNullOrEmpty(model.PhoneNumber))
            {
                var existedPhone = await _context.Users
                    .FirstOrDefaultAsync(u => u.PhoneNumber == model.PhoneNumber && u.Id != user.Id);

                if (existedPhone != null)
                    return BadRequest($"Số điện thoại '{model.PhoneNumber}' đã được sử dụng bởi tài khoản khác.");

                user.PhoneNumber = model.PhoneNumber;
            }
            else
            {
                user.PhoneNumber = null; // cho phép bỏ trống
            }

            // 5. Cập nhật thông tin khác
            user.DisplayName = model.DisplayName;
            user.Id_thanhpho = model.Id_thanhpho;   // đảm bảo 0 nếu không truyền
            user.Id_phuong_xa = model.Id_phuong_xa; // đảm bảo 0 nếu không truyền

            var updateInfo = await UserManager.UpdateAsync(user);
            if (!updateInfo.Succeeded)
                return GetErrorResult(updateInfo);

            // 6. Thay role — chỉ admin mới được phép sửa role
            if (User.IsInRole("admin"))
            {
                var currentRoles = await UserManager.GetRolesAsync(user.Id);
                if (currentRoles.Any())
                {
                    var removeRes = await UserManager.RemoveFromRolesAsync(user.Id, currentRoles.ToArray());
                    if (!removeRes.Succeeded)
                        return GetErrorResult(removeRes);
                }

                if (!string.IsNullOrWhiteSpace(model.Role))
                {
                    var addRes = await UserManager.AddToRoleAsync(user.Id, model.Role);
                    if (!addRes.Succeeded)
                        return GetErrorResult(addRes);
                }
            }

            // 7. Lấy lại tên tỉnh/phường để trả về (nếu có)
            var province = user.Id_thanhpho > 0
                ? await _context.dM_Tinh_Thanhphos
                    .Where(t => t.Id_tinh_thanh_Pho == user.Id_thanhpho)
                    .Select(t => t.Ten_tinh_thanh_pho)
                    .FirstOrDefaultAsync()
                : null;

            var ward = user.Id_phuong_xa > 0
                ? await _context.dM_Phuong_Xas
                    .Where(p => p.Id_phuong_xa == user.Id_phuong_xa)
                    .Select(p => p.Ten_phuong_xa)
                    .FirstOrDefaultAsync()
                : null;

            return Ok(new
            {
                success = true,
                message = "Cập nhật thành công.",
                data = new
                {
                    user.Id,
                    user.UserName,
                    user.Email,
                    user.PhoneNumber,
                    user.DisplayName,
                    ProvinceId = user.Id_thanhpho,
                    ProvinceName = province,
                    WardId = user.Id_phuong_xa,
                    WardName = ward,
                    Role = model.Role
                }
            });
        }



        // xóa người dùng
        [Authorize(Roles = "admin")]
        [HttpDelete, Route("Xoanguoidung")]
        public async Task<IHttpActionResult> DeleteUser([FromUri(Name = "id_user")] string id_user)
        {
            // 1. Tìm user theo id từ URI
            var user = await UserManager.FindByIdAsync(id_user);
            if (user == null)
                return NotFound();

            // 2. Xóa hết role trong bảng AspNetUserRoles
            var currentRoles = await UserManager.GetRolesAsync(user.Id);
            if (currentRoles.Any())
            {
                var removeRes = await UserManager.RemoveFromRolesAsync(user.Id, currentRoles.ToArray());
                if (!removeRes.Succeeded)
                    return GetErrorResult(removeRes);
            }

            // 3. Xóa user
            var deleteResult = await UserManager.DeleteAsync(user);
            if (!deleteResult.Succeeded)
                return GetErrorResult(deleteResult);

            // 4. Trả về kết quả
            return Ok(new
            {
                success = true,
                message = "Xóa user thành công",
            });
        }


        // xóa tài khoản học viên
        [Authorize(Roles = "học viên")]
        [HttpDelete]
        [Route("XoaTaiKhoanHocVien")]
        public async Task<IHttpActionResult> DeleteMyAccount()
        {
         
            var ci = (ClaimsIdentity)User.Identity;
            var userId = ci.FindFirst("userId")?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

     
            var user = await UserManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound();

           
            var currentRoles = await UserManager.GetRolesAsync(user.Id);
            if (currentRoles.Any())
            {
                var removeRes = await UserManager.RemoveFromRolesAsync(user.Id, currentRoles.ToArray());
                if (!removeRes.Succeeded)
                    return GetErrorResult(removeRes);
            }

            var deleteResult = await UserManager.DeleteAsync(user);
            if (!deleteResult.Succeeded)
                return GetErrorResult(deleteResult);

            return Ok(new
            {
                success = true,
                message = "Tài khoản học viên đã được xóa thành công"
            });
        }


        #region Helpers

        private IAuthenticationManager Authentication
        {
            get { return Request.GetOwinContext().Authentication; }
        }

        private IHttpActionResult GetErrorResult(IdentityResult result)
        {
            if (result == null)
            {
                return InternalServerError();
            }

            if (!result.Succeeded)
            {
                if (result.Errors != null)
                {
                    foreach (string error in result.Errors)
                    {
                        ModelState.AddModelError("", error);
                    }
                }

                if (ModelState.IsValid)
                {
                    // No ModelState errors are available to send, so just return an empty BadRequest.
                    return BadRequest();
                }

                return BadRequest(ModelState);
            }

            return null;
        }

        private class ExternalLoginData
        {
            public string LoginProvider { get; set; }
            public string ProviderKey { get; set; }
            public string UserName { get; set; }

            public IList<Claim> GetClaims()
            {
                IList<Claim> claims = new List<Claim>();
                claims.Add(new Claim(ClaimTypes.NameIdentifier, ProviderKey, null, LoginProvider));

                if (UserName != null)
                {
                    claims.Add(new Claim(ClaimTypes.Name, UserName, null, LoginProvider));
                }

                return claims;
            }

            public static ExternalLoginData FromIdentity(ClaimsIdentity identity)
            {
                if (identity == null)
                {
                    return null;
                }

                Claim providerKeyClaim = identity.FindFirst(ClaimTypes.NameIdentifier);

                if (providerKeyClaim == null || String.IsNullOrEmpty(providerKeyClaim.Issuer)
                    || String.IsNullOrEmpty(providerKeyClaim.Value))
                {
                    return null;
                }

                if (providerKeyClaim.Issuer == ClaimsIdentity.DefaultIssuer)
                {
                    return null;
                }

                return new ExternalLoginData
                {
                    LoginProvider = providerKeyClaim.Issuer,
                    ProviderKey = providerKeyClaim.Value,
                    UserName = identity.FindFirstValue(ClaimTypes.Name)
                };
            }
        }

        private static class RandomOAuthStateGenerator
        {
            private static RandomNumberGenerator _random = new RNGCryptoServiceProvider();

            public static string Generate(int strengthInBits)
            {
                const int bitsPerByte = 8;

                if (strengthInBits % bitsPerByte != 0)
                {
                    throw new ArgumentException("strengthInBits must be evenly divisible by 8.", "strengthInBits");
                }

                int strengthInBytes = strengthInBits / bitsPerByte;

                byte[] data = new byte[strengthInBytes];
                _random.GetBytes(data);
                return HttpServerUtility.UrlTokenEncode(data);
            }
        }

        #endregion
    }
}
