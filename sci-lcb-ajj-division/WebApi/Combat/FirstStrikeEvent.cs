namespace WebApi.Combat
{
    public class FirstStrikeEvent : MatchEvent
    {
        public override string EventType => "FirstStrike";

        public int PlayerId { get; set; }

        public int PlayableCardId { get; set; }

        public FirstStrikeEvent(int playerId, int playableCardId)
        {
            PlayerId = playerId;
            PlayableCardId = playableCardId;
            Events = [];
        }
    }
}
