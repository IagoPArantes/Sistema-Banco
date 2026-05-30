package com.example.sistema.de.uma.banco.controller;

import com.example.sistema.de.uma.banco.dto.ClienteDto;
import jakarta.validation.Valid;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;
import com.example.sistema.de.uma.banco.service.ClienteService;

@RequestMapping("/cliente")
@RestController

public class ClienteController {

    @Autowired
    private ClienteService clienteService;

    @PostMapping
    public ResponseEntity<ClienteDto> save(@Valid @RequestBody ClienteDto clienteDto){
        ClienteDto cliente = clienteService.save(clienteDto);
        return ResponseEntity.ok().body(cliente);
    }


}
