
public class TalkMerchant : InteractiveObj
{
    private Merchant merchant;
    private InstantiateCustomer instCustomer;

    public override void Interact()
    {
        merchant = GetComponent<Merchant>();
        instCustomer = merchant.instCustomer;

        if (!merchant.itemsOffered)
        {
            merchant.OfferItems();
            merchant.itemsOffered = true;
        }

        else
        {
            instCustomer.HandleMerchantInv();
        }
    }
}
