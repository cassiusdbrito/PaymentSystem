using PaymentSystem.Application.Errors;
using PaymentSystem.Application.Events;
using PaymentSystem.Application.Queues;
using PaymentSystem.Domain.Factories;
using PaymentSystem.Domain.Repositories;
using PaymentSystem.Domain.Validators;

namespace PaymentSystem.Application.Services
{
    public class PaymentValidateService(
        PaymentValidationFactory paymentValidationFactory,
        PaymentValidatorRepository paymentValidatorRepository)
    {
        public async Task<PaymentProcessEvent> Validate(PaymentValidateEvent paymentValidateEvent)
        {
            var paymentValidation = paymentValidationFactory.Create(paymentValidateEvent);

            try
            {   
                paymentValidation.Start();

                if (!paymentValidateEvent.Payee.ValidId)
                    throw new InvalidDocumentError(paymentValidateEvent.Payee.PersonalId);

                if (!paymentValidateEvent.PayingAgent.ValidId)
                    throw new InvalidDocumentError(paymentValidateEvent.PayingAgent.PersonalId);

                if (!paymentValidateEvent.Payee.Email.Isvalid)
                    throw new InvalidEmailError(paymentValidateEvent.Payee.Email.Value);

                if (!paymentValidateEvent.PayingAgent.Email.Isvalid)
                    throw new InvalidEmailError(paymentValidateEvent.PayingAgent.Email.Value);

                if (paymentValidateEvent.Amount <= 0)
                    throw new InvalidAmountError();

                paymentValidation.Finish();

                return new PaymentProcessEvent(paymentValidateEvent.TraceId, paymentValidateEvent.PaymentId);
            }
            catch(ApplicationException e)
            {
                paymentValidation.Fail($"Payment Validation Failed: {e.Message}");
                throw;
            }
            finally
            {
                await paymentValidatorRepository.Save(paymentValidation);
            }
        }
    }
}
