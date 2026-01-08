using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.OAuth;
using Elearning.Models;
using System.Configuration;

namespace Elearning.Providers
{
    public class ApplicationOAuthProvider : OAuthAuthorizationServerProvider
    {
        private readonly string _publicClientId;

        public ApplicationOAuthProvider(string publicClientId)
        {
            if (publicClientId == null)
            {
                throw new ArgumentNullException("publicClientId");
            }

            _publicClientId = publicClientId;
        }

        //public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        //{
        //    context.OwinContext.Response.Headers.Add("Access-Control-Allow-Origin", new[] { "*" });

        //    var userManager = context.OwinContext.GetUserManager<ApplicationUserManager>();
        //    var roleManager = context.OwinContext.GetUserManager<ApplicationRoleManager>();

        //    ApplicationUser user = await userManager.FindAsync(context.UserName, context.Password);
        //    var roles = await userManager.GetRolesAsync(user.Id);
        //    var roleName = roles.FirstOrDefault();
        //    var role = !string.IsNullOrEmpty(roleName)
        //        ? await roleManager.FindByNameAsync(roleName)
        //        : null;


        //    if (user == null)
        //    {
        //        context.SetError("invalid_grant", "The user name or password is incorrect.");
        //        return;
        //    }

        //    ClaimsIdentity oAuthIdentity = await user.GenerateUserIdentityAsync(userManager,
        //       OAuthDefaults.AuthenticationType);
        //    ClaimsIdentity cookiesIdentity = await user.GenerateUserIdentityAsync(userManager,
        //        CookieAuthenticationDefaults.AuthenticationType);

        //    // Gói thêm userName, userId, roleId vào properties
        //    var data = new Dictionary<string, string>
        //    {
        //        { "userName", user.UserName },
        //        { "userId",   user.Id },
        //        { "roleId",   role?.Id ?? string.Empty }
        //    };


        //    AuthenticationProperties properties = CreateProperties(user.UserName);
        //    AuthenticationTicket ticket = new AuthenticationTicket(oAuthIdentity, properties);
        //    context.Validated(ticket);
        //    context.Request.Context.Authentication.SignIn(cookiesIdentity);
        //}

        //public override Task TokenEndpoint(OAuthTokenEndpointContext context)
        //{
        //    foreach (KeyValuePair<string, string> property in context.Properties.Dictionary)
        //    {
        //        context.AdditionalResponseParameters.Add(property.Key, property.Value);
        //    }

        //    return Task.FromResult<object>(null);
        //}

        //public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        //{
        //    context.OwinContext.Response.Headers.Add("Access-Control-Allow-Origin", new[] { "*" });

        //    var userManager = context.OwinContext.GetUserManager<ApplicationUserManager>();
        //    var roleManager = context.OwinContext.GetUserManager<ApplicationRoleManager>();

        //    // 1. Xác thực user
        //    var user = await userManager.FindAsync(context.UserName, context.Password);
        //    if (user == null)
        //    {
        //        context.SetError("invalid_grant", "Tên đăng nhập hoặc mật khẩu không đúng.");
        //        return;
        //    }

        //    // 2. Lấy role name
        //    var roles = await userManager.GetRolesAsync(user.Id);
        //    var roleName = roles.FirstOrDefault() ?? string.Empty;

        //    // 3. Tạo identity cho token & cookie
        //    var oAuthIdentity = await user.GenerateUserIdentityAsync(userManager, OAuthDefaults.AuthenticationType);
        //    var cookieIdentity = await user.GenerateUserIdentityAsync(userManager, CookieAuthenticationDefaults.AuthenticationType);

        //    // 4. Thêm claim role để [Authorize(Roles=...)] hoạt động
        //    if (!string.IsNullOrEmpty(roleName))
        //    {
        //        oAuthIdentity.AddClaim(new Claim(ClaimTypes.Role, roleName));
        //    }

        //    // 5. Gói userName, userId, roleName vào response body
        //    var data = new Dictionary<string, string>
        //    {
        //        { "userName", user.UserName },
        //        { "userId",   user.Id       },
        //        { "role",     roleName      }
        //    };
        //    var properties = new AuthenticationProperties(data);

        //    // 6. Issue token
        //    var ticket = new AuthenticationTicket(oAuthIdentity, properties);
        //    context.Validated(ticket);
        //    context.Request.Context.Authentication.SignIn(cookieIdentity);
        //}

        //public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        //{
        //    context.OwinContext.Response.Headers.Add("Access-Control-Allow-Origin", new[] { "*" });

        //    var userManager = context.OwinContext.GetUserManager<ApplicationUserManager>();
        //    var roleManager = context.OwinContext.GetUserManager<ApplicationRoleManager>();

        //    // 1. Xác thực user
        //    var user = await userManager.FindAsync(context.UserName, context.Password);
        //    if (user == null)
        //    {
        //        context.SetError("invalid_grant", "Tên đăng nhập hoặc mật khẩu không đúng.");
        //        return;
        //    }

        //    // 2. Lấy role name
        //    var roles = await userManager.GetRolesAsync(user.Id);
        //    var roleName = roles.FirstOrDefault() ?? string.Empty;

        //    // 3. Tạo identity cho token & cookie
        //    var oAuthIdentity = await user.GenerateUserIdentityAsync(userManager, OAuthDefaults.AuthenticationType);
        //    var cookieIdentity = await user.GenerateUserIdentityAsync(userManager, CookieAuthenticationDefaults.AuthenticationType);

        //    // 4. Thêm các claim cần thiết
        //    // 4.1. Role để [Authorize(Roles=...)] hoạt động
        //    if (!string.IsNullOrEmpty(roleName))
        //        oAuthIdentity.AddClaim(new Claim(ClaimTypes.Role, roleName));

        //    // 4.2. Claim userId custom
        //    oAuthIdentity.AddClaim(new Claim("userId", user.Id));

        //    // 4.3. Claim NameIdentifier (để dễ dùng GetUserId())
        //    oAuthIdentity.AddClaim(new Claim(ClaimTypes.NameIdentifier, user.Id));

        //    // 4.4. Claim Name (tên đăng nhập)
        //    oAuthIdentity.AddClaim(new Claim(ClaimTypes.Name, user.UserName));

        //    // 5. Gói userName, userId, roleName vào response body (không bắt buộc, bạn đã có trong claims)
        //    var data = new Dictionary<string, string>
        //    {
        //        { "userName", user.UserName },
        //        { "userId",   user.Id       },
        //        { "role",     roleName      }
        //    };
        //    var properties = new AuthenticationProperties(data);

        //    // 6. Issue token
        //    var ticket = new AuthenticationTicket(oAuthIdentity, properties);
        //    context.Validated(ticket);
        //    context.Request.Context.Authentication.SignIn(cookieIdentity);
        //}



        public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        {
            // Cho phép CORS nếu cần
            context.OwinContext.Response.Headers.Add("Access-Control-Allow-Origin", new[] { "*" });

            // Lấy SignInManager và UserManager từ OWIN
            var signInManager = context.OwinContext.Get<ApplicationSignInManager>();
            var userManager = context.OwinContext.GetUserManager<ApplicationUserManager>();

            // 1. Thử đăng nhập, shouldLockout = true để kích hoạt tính năng lockout
            var result = await signInManager.PasswordSignInAsync(
                context.UserName,
                context.Password,
                isPersistent: false,
                shouldLockout: true);

            switch (result)
            {
                case SignInStatus.Success:
                    // 2. Lấy user và roles
                    var user = await userManager.FindByNameAsync(context.UserName);
                    var roles = await userManager.GetRolesAsync(user.Id);
                    var roleName = roles.FirstOrDefault() ?? string.Empty;

                    // 3. Tạo identities cho token và cookie
                    var oAuthIdentity = await user.GenerateUserIdentityAsync(
                        userManager, OAuthDefaults.AuthenticationType);
                    var cookieIdentity = await user.GenerateUserIdentityAsync(
                        userManager, CookieAuthenticationDefaults.AuthenticationType);

                    // 4. Thêm claim role và các claim cơ bản
                    if (!string.IsNullOrEmpty(roleName))
                        oAuthIdentity.AddClaim(new Claim(ClaimTypes.Role, roleName));
                    oAuthIdentity.AddClaim(new Claim("userId", user.Id));
                    oAuthIdentity.AddClaim(new Claim(ClaimTypes.NameIdentifier, user.Id));
                    oAuthIdentity.AddClaim(new Claim(ClaimTypes.Name, user.UserName));

                    // 5. Gói thêm thông tin vào response nếu cần
                    var data = new Dictionary<string, string>
                    {
                        { "userName", user.UserName },
                        { "userId",   user.Id       },
                        { "role",     roleName      }
                    };
                    var properties = new AuthenticationProperties(data);

                    // 6. Cấp token và sign-in cookie
                    var ticket = new AuthenticationTicket(oAuthIdentity, properties);
                    context.Validated(ticket);
                    context.Request.Context.Authentication.SignIn(cookieIdentity);
                    break;

                case SignInStatus.LockedOut:
                    {
                        var lockedUser = await userManager.FindByNameAsync(context.UserName);
                        if (lockedUser != null)
                        {
                            var lockoutEnd = await userManager.GetLockoutEndDateAsync(lockedUser.Id);
                            if (lockoutEnd > DateTimeOffset.UtcNow)
                            {
                                var remaining = lockoutEnd.UtcDateTime - DateTime.UtcNow;
                                var minutes = (int)remaining.TotalMinutes;
                                var seconds = remaining.Seconds;

                                context.SetError(/*"invalid_grant",*/
                                    $"Tài khoản của bạn đã bị khóa do quá nhiều lần đăng nhập thất bại. Vui lòng thử lại sau {minutes} phút {seconds} giây.");
                                break;
                            }
                        }

                        context.SetError(/*/*"invalid_grant",*/ "Tài khoản của bạn đã bị khóa.");
                        break;
                    }

                //case SignInStatus.RequiresVerification:
                //    context.SetError("invalid_grant",
                //        "Tài khoản yêu cầu xác thực hai bước.");
                //    break;

                case SignInStatus.Failure:
                default:
                    context.SetError(/*"invalid_grant",*/
                        "Tên đăng nhập hoặc mật khẩu không đúng.");
                    break;
            }
        }









        public override Task TokenEndpoint(OAuthTokenEndpointContext context)
        {
            foreach (var kv in context.Properties.Dictionary)
                context.AdditionalResponseParameters.Add(kv.Key, kv.Value);
            return Task.CompletedTask;
        }


        public override Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
        {
            // Resource owner password credentials does not provide a client ID.
            if (context.ClientId == null)
            {
                context.Validated();
            }

            return Task.FromResult<object>(null);
        }

        public override Task ValidateClientRedirectUri(OAuthValidateClientRedirectUriContext context)
        {
            if (context.ClientId == _publicClientId)
            {
                Uri expectedRootUri = new Uri(context.Request.Uri, "/");

                if (expectedRootUri.AbsoluteUri == context.RedirectUri)
                {
                    context.Validated();
                }
            }

            return Task.FromResult<object>(null);
        }

        public static AuthenticationProperties CreateProperties(string userName)
        {
            IDictionary<string, string> data = new Dictionary<string, string>
            {
                { "userName", userName }
            };
            return new AuthenticationProperties(data);
        }
    }
}