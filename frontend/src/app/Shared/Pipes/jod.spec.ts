import { Jod } from './jod';

it('shows local amounts without converting to gateway currency', () => {
  const pipe = new Jod();
  expect(pipe.transform(50)).toEqual('50 JOD');
  expect(pipe.transform(45.75)).toEqual('45.75 JOD');
});
