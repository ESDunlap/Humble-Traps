using System.Drawing;
using System.Numerics;

public interface IPlayerMovement
{
    int Health { get; set;  }
    bool IsPlayer { get;}
    float playerPush { get; set; }

    float colorRed { get; set; }
    float colorGreen { get; set; }
    float colorBlue { get; set; }
}