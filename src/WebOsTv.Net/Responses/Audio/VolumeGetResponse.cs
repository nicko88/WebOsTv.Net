namespace WebOsTv.Net.Responses.Audio
{

    public class VolumeGetResponse : ResponseBase
    {
        public bool returnValue { get; set; }
        public VolumeStatus volumeStatus { get; set; }
        public string callerId { get; set; }

    }
}
