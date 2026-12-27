using System;
using System.Collections.Generic;

namespace Pea.Configuration.Implementation
{
    public class SubProblem
    {
        private Encoding? _encoding;
        public Encoding Encoding
        {
            get => _encoding ?? throw new InvalidOperationException("The Encoding is not set. Call WithEncoding.");
            set => _encoding = value;
        }

        public List<PeaSettingsNamedValue> ParameterSet { get; set; } = new List<PeaSettingsNamedValue>();

        public List<Type> ConflictDetectors { get; set; } = new List<Type>();

        public List<Type> EntityCreators { get; set; } = new List<Type>();

        public Type? Decoder { get; set; }
    }
}
