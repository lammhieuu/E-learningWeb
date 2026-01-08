using Elearning.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace Elearning.Controllers
{
    [RoutePrefix("api/DM_tinh_thanhpho")]
    public class DM_tinh_thanhphoController : ApiController
    {

        private readonly ApplicationDbContext _context = new ApplicationDbContext();

        // danh sách thành phố
        [AllowAnonymous]
        [HttpGet, Route("danhsachthanhpho")]
        [ResponseType(typeof(IEnumerable<DM_tinh_thanhpho>))]
        public async Task<IHttpActionResult> GetDanhSachThanhPho()
        {
            var list = await _context.dM_Tinh_Thanhphos
                                     .Where(t => !t.IsDelete)
                                     .ToListAsync();
            return Ok(list);
        }


        // danh sách phường xã của thành phố
       
        public class TinhWithPhuongXaDto
        {
            public string TenTinhThanhPho { get; set; }
            public IEnumerable<DM_phuong_xa> PhuongXas { get; set; }
        }
        // 2. Cập nhật action
        [HttpGet]
        [Route("danhsachphuong_xa_cua_tinh")]
        [AllowAnonymous]
        [ResponseType(typeof(TinhWithPhuongXaDto))]
        public async Task<IHttpActionResult> GetDanhMucPhuongXa(
            [FromUri(Name = "id_tinh_thanh_pho")] int id_tinh_thanh_pho
        )
        {
            // Lấy thông tin tỉnh
            var tinh = await _context.dM_Tinh_Thanhphos
                                     .Where(t => t.Id_tinh_thanh_Pho == id_tinh_thanh_pho && !t.IsDelete)
                                     .Select(t => new
                                     {
                                         t.Id_tinh_thanh_Pho,
                                         t.Ten_tinh_thanh_pho
                                     })
                                     .FirstOrDefaultAsync();
            if (tinh == null)
                return NotFound();

            // Lấy danh sách phường/xã
            var phuongs = await _context.dM_Phuong_Xas
                                        .Where(p => p.Id_tinh_thanh_Pho == id_tinh_thanh_pho && !p.IsDelete)
                                        .ToListAsync();

            // Gom vào DTO
            var result = new TinhWithPhuongXaDto
            {
                TenTinhThanhPho = tinh.Ten_tinh_thanh_pho,
                PhuongXas = phuongs
            };

            return Ok(result);
        }







        // thêm thành phố
        [Authorize(Roles = "admin")]
        [HttpPost, Route("themthanhpho")]
        [ResponseType(typeof(DM_tinh_thanhpho))]
        public async Task<IHttpActionResult> Create([FromBody] DM_tinh_thanhpho model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Lấy userId từ claim
            var identity = User.Identity as ClaimsIdentity;
            if (!Guid.TryParse(identity?.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

       
            model.IsDelete = false;
            model.CreateBy = userGuid;

            _context.dM_Tinh_Thanhphos.Add(model);
            await _context.SaveChangesAsync();

            return Ok(model);
        }

        // PUT: api/tinhthanhpho/suathanhpho?id=5
        [HttpPut, Route("suathanhpho")]
        [Authorize(Roles = "admin")]
        [ResponseType(typeof(DM_tinh_thanhpho))]
        public async Task<IHttpActionResult> Update(
            [FromUri] int id_tinh_thanhpho,
            [FromBody] DM_tinh_thanhpho model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

          

            // Lấy userId từ claim
            var identity = User.Identity as ClaimsIdentity;
            if (!Guid.TryParse(identity?.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            var existing = await _context.dM_Tinh_Thanhphos.FindAsync(id_tinh_thanhpho);
            if (existing == null)
                return NotFound();


            existing.Ten_tinh_thanh_pho = model.Ten_tinh_thanh_pho;
            existing.UpdateBy = userGuid;
           

            _context.Entry(existing).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(existing);
        }


        [HttpDelete, Route("xoamem_tinhthanhpho")]
        [Authorize(Roles = "admin")]
        public async Task<IHttpActionResult> SoftDelete([FromUri] int id_tinh_thanhpho)
        {
            // Kiểm tra có user nào đang dùng thành phố này không
            bool exists = await _context.Users
                                        .AnyAsync(u => u.Id_thanhpho == id_tinh_thanhpho);
            if (exists)
                return BadRequest($"Không thể xóa (soft) vì có người dùng đang thuộc thành phố Id={id_tinh_thanhpho}.");
            // kiểm tra có phường/xã nào thuộc thành phố này không
            bool wardExists = await _context.dM_Phuong_Xas
                                   .AnyAsync(p => p.Id_tinh_thanh_Pho == id_tinh_thanhpho && !p.IsDelete);
            if (wardExists)
                return BadRequest($"Không thể xóa (soft) vì có phường/xã đang thuộc thành phố Id={id_tinh_thanhpho}.");

            var identity = User.Identity as ClaimsIdentity;
            if (!Guid.TryParse(identity?.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            var entity = await _context.dM_Tinh_Thanhphos.FindAsync(id_tinh_thanhpho);
            if (entity == null)
                return NotFound();

            entity.IsDelete = true;
            entity.UpdateBy = userGuid;
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return StatusCode(HttpStatusCode.NoContent);
        }

        [HttpDelete, Route("xoacung_tinhthanhpho")]
        [Authorize(Roles = "admin")]
        public async Task<IHttpActionResult> HardDelete([FromUri] int id_tinh_thanhpho)
        {
            // Kiểm tra có user nào đang dùng thành phố này không
            bool exists = await _context.Users
                                        .AnyAsync(u => u.Id_thanhpho == id_tinh_thanhpho);
            if (exists)
                return BadRequest($"Không thể xóa (hard) vì có người dùng đang thuộc thành phố Id={id_tinh_thanhpho}.");
            // kiểm trả có phường/xã nào thuộc thành phố này không
            bool wardExists = await _context.dM_Phuong_Xas
                                   .AnyAsync(p => p.Id_tinh_thanh_Pho == id_tinh_thanhpho && !p.IsDelete);
            if (wardExists)
                return BadRequest($"Không thể xóa (soft) vì có phường/xã đang thuộc thành phố Id={id_tinh_thanhpho}.");

            var entity = await _context.dM_Tinh_Thanhphos.FindAsync(id_tinh_thanhpho);
            if (entity == null)
                return NotFound();

            _context.dM_Tinh_Thanhphos.Remove(entity);
            await _context.SaveChangesAsync();

            return StatusCode(HttpStatusCode.NoContent);
        }




    }
}
