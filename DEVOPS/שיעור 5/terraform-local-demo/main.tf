terraform {
  required_providers {
    local = {
      source  = "hashicorp/local"
      version = "~> 2.0"
    }
  }
}

resource "local_file" "welcome_note" {
  filename = "${path.module}/hello.txt"
  content  = "ברוכים הבאים לתרגול Terraform בסביבה מקומית!\n"
}

resource "local_file" "second_note" {
  filename = "${path.module}/aaa.txt"
  content  = "שלום לכולן\n"
}