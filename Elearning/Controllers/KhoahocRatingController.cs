using Elearning.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Data.Entity;


namespace Elearning.Controllers
{
    [RoutePrefix("api/khoahoc/rating")]
    public class KhoahocRatingController : ApiController
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();


        public class KhoahocRatingDto
        {
            public int Rating { get; set; } 
        }

        [HttpPost]
        [Route("upsert")]
        public async Task<IHttpActionResult> UpsertRating([FromUri] int id_khoahoc, [FromBody] KhoahocRatingDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.Identity.GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var khoahoc = await _context.khoa_Hocs.FindAsync(id_khoahoc);
            if (khoahoc == null)
                return NotFound();

            var existing = await _context.khoahoc_Ratings
                .FirstOrDefaultAsync(r => r.Id_khoahoc == id_khoahoc && r.UserId == userId);

            if (existing != null)
            {
                // update
                existing.Rating = dto.Rating;
                existing.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                // insert
                var rating = new Khoahoc_rating
                {
                    Id_khoahoc = id_khoahoc,
                    UserId = userId,
                    Rating = dto.Rating,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.khoahoc_Ratings.Add(rating);
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Đánh giá thành công" });
        }


        // thu hồi đánh giá
        [HttpDelete]
        [Route("remove")]
        public async Task<IHttpActionResult> RemoveRating([FromUri] int id_khoahoc)
        {
            var userId = User.Identity.GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var existing = await _context.khoahoc_Ratings
                .FirstOrDefaultAsync(r => r.Id_khoahoc == id_khoahoc && r.UserId == userId);

            if (existing == null)
                return NotFound();

            _context.khoahoc_Ratings.Remove(existing);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã thu hồi đánh giá" });
        }
    }
}
