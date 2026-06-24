import { Component } from '@angular/core';

@Component({
  standalone: true,
  template: `
    <h2 style="text-align:center;margin-top:100px;color:red">
      Không có quyền truy cập
    </h2>
  `
})
export class NoAccess {}