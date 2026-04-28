using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using tpmodul9_1030823400040.Models;

namespace tpmodul9_103082400040.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MahasiswaController : ControllerBase
    {
        private static List<Mahasiswa> _mahasiswas = new List<Mahasiswa>
        {
            new Mahasiswa { Nama = "Muhamad Rozi", Nim = "103082400040" },
            // Tambahkan anggota kelompok lainnya
        };

        // GET: api/mahasiswa
        [HttpGet]
        public ActionResult<IEnumerable<Mahasiswa>> GetMahasiswas()
        {
            return Ok(_mahasiswas);
        }

        // GET: api/mahasiswa/{index}
        [HttpGet("{index}")]
        public ActionResult<Mahasiswa> GetMahasiswa(int index)
        {
            if (index < 0 || index >= _mahasiswas.Count)
            {
                return NotFound();
            }
            return Ok(_mahasiswas[index]);
        }

        // POST: api/mahasiswa
        [HttpPost]
        public IActionResult PostMahasiswa([FromBody] Mahasiswa mahasiswa)
        {
            _mahasiswas.Add(mahasiswa);
            return CreatedAtAction(nameof(GetMahasiswa), new { index = _mahasiswas.Count - 1 }, mahasiswa);
        }

        // DELETE: api/mahasiswa/{index}
        [HttpDelete("{index}")]
        public IActionResult DeleteMahasiswa(int index)
        {
            if (index < 0 || index >= _mahasiswas.Count)
            {
                return NotFound();
            }
            _mahasiswas.RemoveAt(index);
            return NoContent();
        }
    }
}