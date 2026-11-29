using System;
using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    public interface IPoiHintChooser {
        // A hint of the pool by weight, one not used yet when there is such; null for an empty pool.
        public HintDefinition Choose(HintPoolDefinition pool, ICollection<HintDefinition> used, Random random);
    }
}
