using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Model
{
    public class Spider : Bug
    {
        public bool HasActiveWeb { get; set; } = false;

        [Range(0, int.MaxValue)]
        public int WebDuration { get; set; } = 0;
    }
}
