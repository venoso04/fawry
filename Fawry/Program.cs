using System;
using System.Collections.Generic;
using static Fawry.Program;

namespace Fawry
{
    class Program
    {
        static void Main(string[] args)
        {
            var car = CarFactory.CreateCar("hybrid");

            car.Start();
            car.Accelerate();
            car.Accelerate();
            car.Accelerate();
            car.Brake();
            car.Stop();

            CarFactory.ReplaceEngine(car, "Gas");

            car.Start();
            car.Accelerate();
            car.Accelerate();
            car.Accelerate();
            car.Brake();
            car.Stop();
        }



        public abstract class Engine
        {
            protected int _internalSpeed = 0 ;


            public abstract void OnCarSpeedChanged(int carSpeed);

            public virtual void Increase() => _internalSpeed++;
            public virtual void Decrease() => _internalSpeed--;

        }

        public class GasolineEngine : Engine
        {
            private int _lastSpeed = 0;

            public override void OnCarSpeedChanged(int carSpeed)
            {
                Console.WriteLine("Gas Engine Active");
                if (carSpeed > _lastSpeed) Increase();
                else if (carSpeed < _lastSpeed) Decrease();
                _lastSpeed = carSpeed;
            }

        }

        public class ElectronicEngine : Engine
        {
            private int _lastSpeed = 0;

            public override void OnCarSpeedChanged(int carSpeed)
            {
                Console.WriteLine("Electronic Engine Active");
                if (carSpeed > _lastSpeed) Increase();
                else if (carSpeed < _lastSpeed) Decrease();
                _lastSpeed = carSpeed;
            }

        }

        public class MixedHybridEngine : Engine
        {
            private GasolineEngine gasEngine = new GasolineEngine();
            private ElectronicEngine electricEngine = new ElectronicEngine();

            public override void OnCarSpeedChanged(int carSpeed)
            {
                if (carSpeed < 50)
                {
                    electricEngine.OnCarSpeedChanged(carSpeed);
                }
                else
                {
                    gasEngine.OnCarSpeedChanged(carSpeed);
                }
            }
        }

        public class Car
        {
            private Engine _engine;
            private int _carSpeed;
            protected int maxSpeed = 200;
            protected int increaseSpeed = 20;
            protected int decreaseSpeed = 20;

            public Car(Engine engine)
            {
                _engine = engine;
            }
            public void Start()
            {
                _carSpeed = 0;
                _engine.OnCarSpeedChanged(_carSpeed);
            }

            public void Stop()
            {

                while (_carSpeed > 0)
                {
                    Brake();
                }
                _engine.OnCarSpeedChanged(_carSpeed);
                

            }
            public void Accelerate()
            {
                if (_carSpeed < maxSpeed)
                {
                    _carSpeed += increaseSpeed;
                    _engine.OnCarSpeedChanged(_carSpeed);
                }

            }
            public void Brake()
            {
                if (_carSpeed > 0)
                {
                    _carSpeed -= decreaseSpeed;
                    _engine.OnCarSpeedChanged(_carSpeed);
                }
            }
            public void ReplaceEngine(Engine engine)
            {
                if (_carSpeed != 0)
                {
                    Console.WriteLine("Stopping the car first!");
                    Stop();
                }
                _engine = engine;
            }

        }

        public class CarFactory
        {
            public static Car CreateCar(string engineType)
            {
                engineType = engineType.ToLower();

                return engineType switch
                {
                    "gas" => new Car(new GasolineEngine()),
                    "electric" => new Car(new ElectronicEngine()),
                    "hybrid" => new Car(new MixedHybridEngine())
                };
            }

            public static void ReplaceEngine(Car car, string engineType)
            {
                Engine newEngine = engineType.ToLower() switch
                {
                    "gas" => new GasolineEngine(),
                    "electric" => new ElectronicEngine(),
                    "hybrid" => new MixedHybridEngine()
                };

                car.ReplaceEngine(newEngine);
            }


        }
    }
}

