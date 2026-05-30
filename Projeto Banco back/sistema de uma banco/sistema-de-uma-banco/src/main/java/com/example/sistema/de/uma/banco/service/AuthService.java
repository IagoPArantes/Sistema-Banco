package com.example.sistema.de.uma.banco.service;

import com.example.sistema.de.uma.banco.dto.LoginDto;
import com.example.sistema.de.uma.banco.entity.Cliente;
import com.example.sistema.de.uma.banco.repository.ClienteRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.security.crypto.bcrypt.BCryptPasswordEncoder;
import org.springframework.stereotype.Service;
import org.springframework.web.bind.annotation.PostMapping;

@Service
public class AuthService {

    @Autowired
    private static ClienteRepository clienteRepository;

    @Autowired
    private static BCryptPasswordEncoder encoder;



    public static boolean login(LoginDto dto) {

        Cliente cliente = clienteRepository.findByCpf(dto.getCpf());

        if (cliente != null &&
                new BCryptPasswordEncoder().matches(dto.getSenha(), cliente.getSenha())) {

            return true;
        }

        return false;
    }
}