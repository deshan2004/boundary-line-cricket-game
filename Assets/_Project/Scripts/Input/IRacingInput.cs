namespace MobileRacing.Input
{
    /// <summary>
    /// Decoupled input interface for car racing controls.
    /// Allows seamless switching between Mobile Touch UI, Accelerometer/Gyro, Gamepad, or Keyboard.
    /// </summary>
    public interface IRacingInput
    {
        /// <summary>Steering input: -1.0 (hard left) to +1.0 (hard right).</summary>
        float Steering { get; }

        /// <summary>Throttle/Gas pedal: 0.0 (idle) to 1.0 (full throttle).</summary>
        float Throttle { get; }

        /// <summary>Brake / Reverse pedal: 0.0 (released) to 1.0 (full brake).</summary>
        float Brake { get; }

        /// <summary>Handbrake / Drift button.</summary>
        bool Handbrake { get; }

        /// <summary>Nitro boost activation.</summary>
        bool Nitro { get; }

        /// <summary>Quick vehicle respawn / track reset.</summary>
        bool Respawn { get; }
    }
}
