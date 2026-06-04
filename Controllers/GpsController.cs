using Microsoft.AspNetCore.Mvc;

namespace ulasim_sitesi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GpsController : ControllerBase
    {
        // Static kalarak veriyi hafızada tutuyoruz
        public static double SonEnlem = 0;
        public static double SonBoylam = 0;

        // OwnTracks POST isteği atar, veriyi Body'den okumalıyız
        [HttpPost("update")]
        public IActionResult Update([FromBody] OwnTracksData data)
        {
            if (data != null)
            {
                SonEnlem = data.lat;
                SonBoylam = data.lon;

                System.Console.WriteLine($"---> KONUM ALINDI: {SonEnlem}, {SonBoylam} (ID: {data.tid})");
            }
            return Ok();
        }

       [HttpGet("son-konum")]
public IActionResult GetSonKonum()
{
    // CultureInfo.InvariantCulture kullanarak sayıların 40.77 (noktalı) gelmesini sağlıyoruz
    return Ok(new { 
        lat = SonEnlem.ToString(System.Globalization.CultureInfo.InvariantCulture), 
        lon = SonBoylam.ToString(System.Globalization.CultureInfo.InvariantCulture) 
    });
}
    }

    // OwnTracks'ten gelen veriyi karşılamak için yardımcı sınıf
    public class OwnTracksData {
        public double lat { get; set; }
        public double lon { get; set; }
        public string tid { get; set; } // Tracker ID
    }
}