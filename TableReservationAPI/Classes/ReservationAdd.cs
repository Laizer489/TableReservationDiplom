namespace TableReservationAPI.Classes
{
    public class ReservationAdd
    {
        public int id { get; set; }
        public int tableID { get; set; }
        public int userId { get; set; }
        public int peoples { get; set; }
        public TimeOnly startTime { get; set; }
        public TimeOnly endTime { get; set; }
        public DateOnly date {  get; set; }
        public string status { get; set; }
        public string phone { get; set; }
    }
}
