using System;
using System.Collections.Generic;
using System.Text;

namespace WorldRank.Exceptions;

public class WalletBlockedException : WalletException
{
    public WalletBlockedException(string message) : base(message)
    {
    }
}
