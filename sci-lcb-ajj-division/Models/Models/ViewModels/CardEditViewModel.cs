namespace Models.Models.ViewModels
{
    public class CardPowerEditViewModel
    {
        public int PowerId { get; set; }
        public string PowerLabel { get; set; } = "";
        public bool IsSelected { get; set; }
        public int Value { get; set; }
    }

    public class CardEditViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Attack { get; set; }
        public int Health { get; set; }
        public int Cost { get; set; }
        public string ImageUrl { get; set; } = "";
        public bool IsSpell { get; set; }

        public List<CardPowerEditViewModel> Powers { get; set; } = [];

        public int? SelectedPowerId { get; set; }
        public int SelectedPowerValue { get; set; } = 1;
    }
}
