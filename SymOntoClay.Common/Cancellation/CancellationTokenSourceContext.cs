using SymOntoClay.Common.SerializationToImage.Attributes;
using System;
using System.Threading;

namespace SymOntoClay.Common.Cancellation
{
    public class CancellationTokenSourceContext : BaseCancellationContext
    {
        public CancellationTokenSourceContext()
            : this(new CancellationTokenSource())
        {
        }

        public CancellationTokenSourceContext(CancellationTokenSource cancellationTokenSource)
        {
            if(cancellationTokenSource == null)
            {
                throw new ArgumentNullException(nameof(cancellationTokenSource));
            }
            
            _cancellationTokenSource = cancellationTokenSource;
        }

        [SystemNoSerializedMember]
        private readonly CancellationTokenSource _cancellationTokenSource;

        /// <inheritdoc/>
        public override bool IsCancellationRequested => _cancellationTokenSource?.IsCancellationRequested ?? false;

        /// <inheritdoc/>
        public override CancellationToken Token => _cancellationTokenSource.Token;

        /// <inheritdoc/>
        public void Cancel()
        {
            try
            {
                _cancellationTokenSource.Cancel();
            }
            catch (ObjectDisposedException)
            {
                // Do nothing.
            }
        }

        /// <inheritdoc/>
        protected override void OnDisposing()
        {
            base.OnDisposing();

            _cancellationTokenSource.Dispose();
        }
    }
}
