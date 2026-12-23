using Pea.Chromosome;
using Pea.Configuration.Implementation;
using Pea.Entity;
using Pea.Evaluation;

namespace Pea.Configuration
{
    public class SubProblemBuilder
    {
        public SubProblem SubProblem;

        public SubProblemBuilder()
        {
            SubProblem = new SubProblem();
        }

        public EncodingBuilder WithEncoding<CT>(string key) where CT : IChromosomeFactory => new EncodingBuilder(SubProblem, key, typeof(CT));

        public SubProblemBuilder WithDecoder<DT>() where DT: EvaluationBase
        {
            SubProblem.Decoder = typeof(DT);
            return this;
        }

        public SubProblemBuilder AddConflictDetector<CDT>() where CDT: IConflictDetector, new()
        {
            SubProblem.ConflictDetectors.Add(typeof(CDT));
            return this;
        }

        public SubProblemBuilder AddEntityCreator<ECT>() where ECT: IEntityCreator
		{
            SubProblem.EntityCreators.Add(typeof(ECT));
            return this;
		}

        public SubProblemBuilder SetParameter(string parameterKey, double parameterValue)
        {
            SubProblem.ParameterSet.Add(new PeaSettingsNamedValue(parameterKey, parameterValue));
            return this;
        }

        public SubProblem Build()// (List<PeaSettingsNamedValue> globalParameters)
        {
            //globalParameters.AddRange(SubProblem.ParameterSet);
            //SubProblem.ParameterSet = globalParameters;
            return SubProblem;
        }
    }
}
