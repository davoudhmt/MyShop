import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Permission } from '../services/permission';

@Component({
  selector: 'app-permissions-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './list.html',
  styleUrl: './list.scss'
})
export class List implements OnInit {
  permissions: any[] = [];
  isLoading = false;

  constructor(private permissionService: Permission) { }

  ngOnInit(): void {
    console.log('کامپوننت لیست مجوزها لود شد!');
    this.loadPermissions();
  }

  loadPermissions(): void {
    this.isLoading = true;
    this.permissionService.getPermissions(1, 10).subscribe({
      next: (response) => {
        this.permissions = response.data.items;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading permissions:', error);
        this.isLoading = false;
      }
    });
  }
}