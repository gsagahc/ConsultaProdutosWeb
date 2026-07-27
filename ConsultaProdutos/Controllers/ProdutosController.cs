
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConsultaProdutos.Models;

public class ProdutosController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProdutosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: TB_PRODUTOSS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.tb_produtos.ToListAsync());
    }

    // GET: TB_PRODUTOSS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tb_produtos = await _context.tb_produtos
            .FirstOrDefaultAsync(m => m.Id_produto == id);
        if (tb_produtos == null)
        {
            return NotFound();
        }

        return View(tb_produtos);
    }

    // GET: TB_PRODUTOSS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TB_PRODUTOSS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_produto,tbprd_nome,tbprd_precovenda")] Produtos tb_produtos)
    {
        if (ModelState.IsValid)
        {
            _context.Add(tb_produtos);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(tb_produtos);
    }

    // GET: TB_PRODUTOSS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tb_produtos = await _context.tb_produtos.FindAsync(id);
        if (tb_produtos == null)
        {
            return NotFound();
        }
        return View(tb_produtos);
    }

    // POST: TB_PRODUTOSS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("id_produto,tbprd_nome,tbprd_precovenda")] Produtos tb_produtos)
    {
        if (id != tb_produtos.Id_produto)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(tb_produtos);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Tb_produtosExists(tb_produtos.Id_produto))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(tb_produtos);
    }

    // GET: TB_PRODUTOSS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tb_produtos = await _context.tb_produtos
            .FirstOrDefaultAsync(m => m.Id_produto == id);
        if (tb_produtos == null)
        {
            return NotFound();
        }

        return View(tb_produtos);
    }

    // POST: TB_PRODUTOSS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var tb_produtos = await _context.tb_produtos.FindAsync(id);
        if (tb_produtos != null)
        {
            _context.tb_produtos.Remove(tb_produtos);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool Tb_produtosExists(int? id)
    {
        return _context.tb_produtos.Any(e => e.Id_produto == id);
    }
}
