using System;

namespace Ankany.Shared.Models
{
    public enum Statut
    {
        EnAttente,
        Accepte,
        Refuse
    }
    public class Reservation
    {
        public int Id {get; set;}
        public int SalleID {get; set;}
        public int DemandeurID {get; set; }
        public int TraiteID {get; set;}

        public String Periode {get; set;}

        public Statut Statut {get; set;}
        public String Motif {get; set;}
        public String MotifRefus {get; set;}
        public DateTime DateCreation {get; set;}
        public DateTime DateDecision {get; set;}

    }
    
}
 