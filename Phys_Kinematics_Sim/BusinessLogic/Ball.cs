using System;
using System.Collections.Generic;
using System.Text;

namespace Phys_Kinematics_Sim.BusinessLogic
{
    public class Ball
    {
        double _mass;
        Image _img;
        double _trackLength;
        double _velocity;

        public Ball (Image img, Image background )
        {
            _img = img;
            _mass = 0.0055;
            _velocity = 0;
        }
    }
}
