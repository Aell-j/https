namespace MyCinemaAPI.Models
{
    public class Favourite
    {
            public int Id { get; set; }
            public int UserId { get; set; }
            public int FilmId { get; set; }
            public User User { get; set; }
            public Film Film { get; set; }
        }
    }
}
