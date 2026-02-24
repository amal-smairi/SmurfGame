using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Model
{
    public class BzzFly : Bug
    {
        public bool IsFlying { get; set; } = true;

        [Range(1.0, 5.0)]
        public double FlySpeedMultiplier { get; set; } = 1.5;
    }
}
