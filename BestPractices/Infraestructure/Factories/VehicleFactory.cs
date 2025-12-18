using Best_Practices.ModelBuilders;
using Best_Practices.Models;
using System;
using System.Collections.Generic;

namespace Best_Practices.Infraestructure.Factories
{
    public class VehicleFactory
    {
        private readonly Dictionary<string, Func<Vehicle>> _registry;

        public VehicleFactory()
        {
            _registry = new Dictionary<string, Func<Vehicle>>();
        }

        public void RegisterModel(string key, Func<Vehicle> creator)
        {
            if (_registry.ContainsKey(key))
                _registry[key] = creator;
            else
                _registry.Add(key, creator);
        }

        public Vehicle Create(string key)
        {
            if (_registry.ContainsKey(key))
            {
                return _registry[key].Invoke();
            }

            throw new ArgumentException("Modelo no registrado: " + key);
        }
    }
}
