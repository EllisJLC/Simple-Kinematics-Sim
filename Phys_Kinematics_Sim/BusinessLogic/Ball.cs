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
        double _appliedForce;

        public Ball (Image img, Image background )
        {
            _img = img;
            _mass = 0.0055; // mass in kg
            _velocity = 0; // velocity in m/s
            _appliedForce = 0.05; // force in N
        }

        public double Mass
        {
            get { return _mass; }
            set { _mass = value; }
        }

        public double Force
        {
            get { return _appliedForce; }
            set { _appliedForce = value; }
        }
    }
}
