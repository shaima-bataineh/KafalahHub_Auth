import { Observable, of } from 'rxjs';
import { PaginatedResponse } from '../../Models/PaginatedResponse';
import { Pagination } from './pagination';

class TestPagination extends Pagination<string> {
  getData(page: number): Observable<PaginatedResponse<string>> {
    return of({
      items: ['a', 'b'],
      pageNumber: page,
      totalCount: 4,
      totalPages: 2,
    } as PaginatedResponse<string>);
  }
}

describe('Pagination', () => {
  let directive: TestPagination;

  beforeEach(() => {
    directive = new TestPagination();
    directive.ngOnInit();
  });

  it('loads the first page on init', () => {
    expect(directive.items()).toEqual(['a', 'b']);
    expect(directive.totalPage()).toBe(2);
    expect(directive.loading()).toBe(false);
  });

  it('goes to the next page and back', () => {
    directive.nextPage();
    expect(directive.currentPage()).toBe(2);

    directive.previousPage();
    expect(directive.currentPage()).toBe(1);
  });

  it('does not go past the first or last page', () => {
    directive.previousPage();
    expect(directive.currentPage()).toBe(1);

    directive.nextPage();
    directive.nextPage();
    expect(directive.currentPage()).toBe(2);
  });
});