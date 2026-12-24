using System;

namespace Rewired.Data.Mapping
{
    [Serializable]
    public sealed class CustomCalculation_LogitechGRacingWheelPedals : CustomCalculation
    {
        public enum Mode
        {
            SharedAxis = 0,
            SeparateAxes = 1
        }
    }
}
