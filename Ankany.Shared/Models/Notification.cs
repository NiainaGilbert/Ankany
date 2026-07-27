namespace Ankany.Shared.Models
{
    public class Notification
    {
        public int Id {get; set;}

        public int ReservationID {get; set;}
        public int DestinataireID {get; set;}
        public String Contenu {get; set;}
        public DateTime DateEnvoi {get; set;}

        public Boolean EnvoyeAvecSucces {get; set;}
    }
    
}