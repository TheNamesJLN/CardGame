using System.Text.Json.Serialization;

namespace Models.Models
{
    public class PlayableCardStatus
    {
        public int Id { get; set; }
        public int PlayableCardId { get; set; }
        [JsonIgnore]
        public virtual PlayableCard PlayableCard { get; set; }
        public int StatusId { get; set; }
        public virtual Status Status { get; set; }
        public int Value { get; set; }
    }
}
