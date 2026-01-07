using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Model1;

namespace DAL
{
    public class GiftCardDAL
    {
        private CGVModel db = new CGVModel();

        public GiftCard GetGiftCard(string serial)
        {
            return db.GiftCards.Find(serial);
        }

        public bool UpdateBalance(string serial, decimal amountToDeduct)
        {
            var card = db.GiftCards.Find(serial);
            if (card != null)
            {
                if (card.SoDu >= amountToDeduct)
                {
                    card.SoDu -= amountToDeduct;
                    db.SaveChanges();
                    return true;
                }
            }
            return false;
        }
    }
}
