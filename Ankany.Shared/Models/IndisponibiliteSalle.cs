namespace Ankany.Shared.Models
{
    public class IndisponibiliteSalle
    {
        public int Id {get; set;}
        public int SalleID {get; set;}
        public String Periode {get; set;}
        public String Motif {get; set;}
        public DateTime DateCreation {get; set;}
    }
    
}