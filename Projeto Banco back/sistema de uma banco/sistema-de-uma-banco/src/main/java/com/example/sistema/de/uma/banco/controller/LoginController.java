package com.example.sistema.de.uma.banco.controller;


import com.example.sistema.de.uma.banco.dto.LoginDto;
import com.example.sistema.de.uma.banco.service.AuthService;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;

public class LoginController {

    @PostMapping("/login")
    public ResponseEntity<String> login(@RequestBody LoginDto dto) {
        boolean loginValido = AuthService.login(dto);

        if (loginValido) {
            return ResponseEntity.ok("Login realizado com sucesso!");
        } else {
            return ResponseEntity.status(HttpStatus.UNAUTHORIZED)
                    .body("CPF ou senha inválidos");
        }
    }



}
