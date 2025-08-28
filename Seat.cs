namespace RailwayManagementSystem
{
    public class Seat
    {
        public int Number { get; set; }
        public bool IsOccupied { get; set; }

        // Властивість для відображення у ComboBox
        public string DisplayText => $"Місце {Number}";

        // Опціонально: перевизначити ToString, щоб ComboBox показував DisplayText
        public override string ToString()
        {
            return DisplayText;
        }
    }
}
