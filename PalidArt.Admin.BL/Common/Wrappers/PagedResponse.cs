using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalidArt.Admin.BL.Common.Wrappers;
public class PagedResponse<T>
{
    public IReadOnlyList<T> Items { get; init; } = [];

    public PaginationMeta Meta { get; init; } = default!;
}
